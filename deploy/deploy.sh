#!/usr/bin/env bash
# Non-interactive deployment helper (equivalent to deploy.ps1, usable from Git Bash / CI).
# Password is read from DEPLOY_PASS and never stored in the repository.
set -Eeuo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
SERVER="${DEPLOY_SERVER:-117.62.207.234}"
REMOTE_USER="${DEPLOY_USER:-root}"
SSH_PORT="${DEPLOY_SSH_PORT:-22}"
HTTP_PORT="${DEPLOY_HTTP_PORT:-8080}"
RELEASE_ID="$(date -u +%Y%m%dT%H%M%SZ)"
# 发布页的批次号：真实 git commit，后台可据此跳转 GitHub 查看本次代码变更。
RELEASE_REF="$(git -C "$ROOT" rev-parse HEAD 2>/dev/null || true)"
if [ -z "$RELEASE_REF" ]; then
  echo "Warning: cannot read git HEAD; the release page will fall back to a random batch id." >&2
elif [ -z "$(git -C "$ROOT" branch -r --contains "$RELEASE_REF" 2>/dev/null)" ]; then
  echo "Warning: HEAD $RELEASE_REF is not pushed to any remote branch; its GitHub link will 404." >&2
fi

ARCHIVE="/tmp/qdcdata-${RELEASE_ID}.tar.gz"
PUBLISH_DIR="$ROOT/artifacts/linux-x64"
DEPLOY_DIR="$ROOT/deploy"
TARGET="${REMOTE_USER}@${SERVER}"
SSH_OPTS=(-o StrictHostKeyChecking=yes -o ConnectTimeout=20)
ASKPASS=""

cleanup() {
  if [ -n "$ASKPASS" ] && [ -f "$ASKPASS" ]; then rm -f "$ASKPASS" || true; fi
  if [ -f "$ARCHIVE" ]; then rm -f "$ARCHIVE" || true; fi
}
trap cleanup EXIT

for tool in npm dotnet ssh scp tar curl; do
  command -v "$tool" >/dev/null 2>&1 || { echo "Missing command: $tool" >&2; exit 1; }
done

if [ -n "${DEPLOY_PASS:-}" ]; then
  export DEPLOY_PASS
  ASKPASS="/tmp/qdcdata-askpass-$$"
  printf '#!/bin/sh\nprintf "%%s" "$DEPLOY_PASS"\n' > "$ASKPASS"
  chmod 700 "$ASKPASS"
  export SSH_ASKPASS="$ASKPASS"
  export SSH_ASKPASS_REQUIRE=force
  export DISPLAY="${DISPLAY:-:0}"
fi

echo "==> Build frontend"
(cd "$ROOT/frontend" && npm install --no-audit --no-fund && npm run build)

echo "==> Publish self-contained linux-x64 API"
dotnet publish "$ROOT/backend/api/api.csproj" -c Release -r linux-x64 --self-contained true -o "$PUBLISH_DIR"

# Old Order.txt files left in the publish directory are no longer used (_Order.txt is).
find "$PUBLISH_DIR/Migrations" -type f -name 'Order.txt' -delete 2>/dev/null || true

if [ ! -f "$PUBLISH_DIR/quant-hub" ] || [ ! -f "$PUBLISH_DIR/wwwroot/index.html" ]; then
  echo "Publish output is missing the API executable or frontend files." >&2
  exit 1
fi

echo "==> Archive $RELEASE_ID"
tar -czf "$ARCHIVE" -C "$PUBLISH_DIR" .

echo "==> Upload to $TARGET"
scp -P "$SSH_PORT" "${SSH_OPTS[@]}" "$ARCHIVE" "$DEPLOY_DIR/install-server.sh" "$DEPLOY_DIR/qdcdata.service" "$TARGET:/tmp/"

echo "==> Install and restart service"
ssh -p "$SSH_PORT" "${SSH_OPTS[@]}" "$TARGET" "bash /tmp/install-server.sh /tmp/$(basename "$ARCHIVE") $RELEASE_ID $HTTP_PORT $RELEASE_REF"

echo "==> Remote health check"
curl --fail --silent "http://$SERVER:$HTTP_PORT/api/health" && echo

echo "Deployment complete: http://$SERVER:$HTTP_PORT"
