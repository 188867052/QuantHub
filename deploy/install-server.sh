#!/usr/bin/env bash
set -Eeuo pipefail

archive="${1:?deployment archive required}"
release_id="${2:?release id required}"
http_port="${3:?HTTP port required}"
release_ref="${4:-}"

if [[ "$(id -u)" -ne 0 ]]; then
    echo "Run this installer as root." >&2
    exit 1
fi

if [[ ! "$release_id" =~ ^[0-9]{8}T[0-9]{6}Z$ ]]; then
    echo "Invalid release id." >&2
    exit 1
fi

if [[ ! "$http_port" =~ ^[0-9]{1,5}$ ]] || (( http_port < 1 || http_port > 65535 )); then
    echo "Invalid HTTP port." >&2
    exit 1
fi

# 发布批次号（git commit sha），后台发布页据此跳转 GitHub；留空则后端回退随机串。
if [[ -n "$release_ref" && ! "$release_ref" =~ ^[A-Za-z0-9][A-Za-z0-9._/-]{0,119}$ ]]; then
    echo "Invalid release ref." >&2
    exit 1
fi

if [[ "$(uname -m)" != "x86_64" ]]; then
    echo "This bundle requires an x86_64 Linux host." >&2
    exit 1
fi

for command_name in tar systemctl curl python3; do
    if ! command -v "$command_name" >/dev/null 2>&1; then
        echo "Required command is missing: $command_name" >&2
        exit 1
    fi
done

if ! id qdcdata >/dev/null 2>&1; then
    useradd --system --home-dir /var/lib/qdcdata --shell /sbin/nologin qdcdata
fi

install -d -m 0755 /opt/qdcdata/releases /etc/qdcdata
install -d -o qdcdata -g qdcdata -m 0750 /var/lib/qdcdata

release_dir="/opt/qdcdata/releases/$release_id"
staging_dir="/opt/qdcdata/releases/.${release_id}.staging"
rm -rf -- "$staging_dir"
install -d -m 0755 "$staging_dir"
tar -xzf "$archive" -C "$staging_dir"

if [[ ! -f "$staging_dir/quant-hub" || ! -f "$staging_dir/wwwroot/index.html" ]]; then
    echo "The uploaded bundle is missing the API executable or frontend files." >&2
    rm -rf -- "$staging_dir"
    exit 1
fi

find "$staging_dir" -type d -exec chmod 0755 {} +
find "$staging_dir" -type f -exec chmod 0644 {} +
chmod 0755 "$staging_dir/quant-hub"
chown -R root:root "$staging_dir"
rm -rf -- "$release_dir"
mv -- "$staging_dir" "$release_dir"

if [[ ! -f /etc/qdcdata/qdcdata.env ]]; then
    if ! command -v openssl >/dev/null 2>&1; then
        echo "openssl is required to generate the initial JWT signing key." >&2
        exit 1
    fi

    jwt_key="$(openssl rand -hex 48)"
    umask 077
    cat > /etc/qdcdata/qdcdata.env <<EOF
ASPNETCORE_ENVIRONMENT=Production
Database__Provider=SqlServer
ConnectionStrings__Default=Server=localhost,1433;Database=quant-hub;User Id=sa;Password=REPLACE_WITH_SQL_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=True;Encrypt=False;Connect Timeout=30
Jwt__Key=$jwt_key
EOF
    chmod 0600 /etc/qdcdata/qdcdata.env
fi

# 每次部署刷新发布批次号：systemd 的 EnvironmentFile 在后文 restart 时重新读取。
sed -i '/^Release__Ref=/d' /etc/qdcdata/qdcdata.env
if [[ -n "$release_ref" ]]; then
    printf 'Release__Ref=%s\n' "$release_ref" >> /etc/qdcdata/qdcdata.env
fi

# SSO 配置：幂等追加。共享密钥从 /etc/sso/sso.env 读取（SSO 首次部署时生成），
# 保证业务系统与 SSO 的 clientSecret 完全一致；SSO 尚未部署时用占位符并告警。
if ! grep -q '^Sso__ClientSecret=' /etc/qdcdata/qdcdata.env 2>/dev/null; then
    sso_secret="replace-with-the-quant-secret-from-sso-env"
    if [[ -f /etc/sso/sso.env ]]; then
        generated="$(sed -n 's/^Sso__Clients__quant__Secret=//p' /etc/sso/sso.env | head -n1)"
        [[ -n "$generated" ]] && sso_secret="$generated"
    else
        echo "WARNING: /etc/sso/sso.env not found; SSO clientSecret is a placeholder. Deploy SSO first and update /etc/qdcdata/qdcdata.env." >&2
    fi
    # 地址不写死：默认按本机 IP 与本次部署端口推导，可用 PUBLIC_HOST / SSO_SERVER_URL / PUBLIC_BASE_URL 覆盖。
    public_host="${PUBLIC_HOST:-$(hostname -I 2>/dev/null | awk '{print $1}')}"
    sso_server_url="${SSO_SERVER_URL:-http://${public_host}:8083}"
    public_base_url="${PUBLIC_BASE_URL:-http://${public_host}:${http_port}}"
    cat >> /etc/qdcdata/qdcdata.env <<EOF
Sso__Enabled=true
Sso__ServerUrl=$sso_server_url
Sso__ClientId=quant
Sso__ClientSecret=$sso_secret
Sso__RedirectUri=$public_base_url/api/auth/sso/callback
EOF
    chmod 0600 /etc/qdcdata/qdcdata.env
fi

install -m 0644 /tmp/qdcdata.service /etc/systemd/system/qdcdata.service
install -d -m 0755 /etc/systemd/system/qdcdata.service.d
cat > /etc/systemd/system/qdcdata.service.d/listen.conf <<EOF
[Service]
Environment=ASPNETCORE_URLS=http://0.0.0.0:$http_port
EOF

ln -sfn "$release_dir" /opt/qdcdata/current.next
mv -Tf /opt/qdcdata/current.next /opt/qdcdata/current

if systemctl is-active --quiet firewalld; then
    firewall-cmd --permanent "--add-port=${http_port}/tcp"
    firewall-cmd --reload
fi

systemctl daemon-reload
systemctl enable qdcdata.service
systemctl restart qdcdata.service

ready=0
for _ in $(seq 1 120); do
    if curl --fail --silent "http://127.0.0.1:${http_port}/api/health" >/dev/null; then
        ready=1
        break
    fi
    sleep 1
done

if [[ "$ready" -ne 1 ]]; then
    systemctl --no-pager --full status qdcdata.service || true
    journalctl -u qdcdata.service -n 60 --no-pager || true
    exit 1
fi

# 自动清理旧 release：保留最近 5 个（KEEP_RELEASES 可覆盖），当前运行版本永不删除。
# 自包含发布每个版本约 220MB，避免历史版本累积撑满磁盘。
KEEP_RELEASES="${KEEP_RELEASES:-5}"
current_release="$(basename "$(readlink -f /opt/qdcdata/current)")"
mapfile -t all_releases < <(find /opt/qdcdata/releases -maxdepth 1 -mindepth 1 -type d \
    -name '20??????T??????Z' -printf '%f\n' | sort)
removed=0
for (( i = 0; i < ${#all_releases[@]} - KEEP_RELEASES; i++ )); do
    old="${all_releases[$i]}"
    [[ "$old" == "$current_release" ]] && continue
    rm -rf -- "/opt/qdcdata/releases/$old"
    removed=$((removed + 1))
done
# 清理残留 staging 目录。
find /opt/qdcdata/releases -maxdepth 1 -mindepth 1 -type d -name '.*.staging' -exec rm -rf -- {} + 2>/dev/null || true
# 清理远端上传的历史归档包（每次部署一个，约 95MB），安装完成后即无用。
find /tmp -maxdepth 1 -type f -name 'qdcdata-20??????T??????Z.tar.gz' -mmin +5 -delete 2>/dev/null || true
rm -f -- "$archive" 2>/dev/null || true
if (( removed > 0 )); then
    echo "Pruned $removed old release(s), kept the latest $KEEP_RELEASES."
fi

echo "Deployment ready: http://$(hostname -I | awk '{print $1}'):${http_port}"
echo "API health: http://127.0.0.1:${http_port}/api/health"
echo "SQL Server connection: configure ConnectionStrings__Default in /etc/qdcdata/qdcdata.env"
