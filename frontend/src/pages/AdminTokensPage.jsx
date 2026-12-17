import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const formatTime = (value) => {
  if (!value) return "—";
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? "—" : date.toLocaleString("zh-CN", { hour12: false });
};

const toLocalInput = (value) => {
  if (!value) return "";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return "";
  const pad = (part) => String(part).padStart(2, "0");
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
};

export default function AdminTokensPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("system.variables.manage");
  const [status, setStatus] = useState(null);
  const [token, setToken] = useState("");
  const [expiresAt, setExpiresAt] = useState("");
  const [checkResult, setCheckResult] = useState(null);
  const [busy, setBusy] = useState(false);
  const [checking, setChecking] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    setBusy(true);
    apiRequest("/admin/tokens")
      .then((data) => {
        if (active) {
          setStatus(data);
          setExpiresAt(toLocalInput(data.expiresAtUtc));
          setError("");
        }
      })
      .catch((requestError) => { if (active) setError(requestError.message); })
      .finally(() => { if (active) setBusy(false); });
    return () => { active = false; };
  }, [canManage]);

  const save = async (event) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    setNotice("");
    try {
      const data = await apiRequest("/admin/tokens", {
        method: "PUT",
        body: JSON.stringify({
          token: token.trim() || null,
          expiresAtUtc: expiresAt ? new Date(expiresAt).toISOString() : null,
          clearExpiry: !expiresAt
        })
      });
      setStatus(data);
      setToken("");
      setNotice("Token 配置已保存。");
      setCheckResult(null);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setBusy(false);
    }
  };

  const checkToken = async () => {
    setChecking(true);
    setError("");
    try {
      setCheckResult(await apiRequest("/admin/tokens/check", { method: "POST" }));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setChecking(false);
    }
  };

  const isExpired = status?.expiresAtUtc && new Date(status.expiresAtUtc).getTime() <= Date.now();

  return <div className="admin-shell sync-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · TOKEN MANAGEMENT</SectionLabel>
      <h1>Token 管理</h1>
      <p>管理 Tushare 访问凭据、预计失效时间，并手动调用测试接口验证当前配置。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问 Token 管理。</div>}
    {isAuthenticated && !canManage && <div className="admin-message">当前账户没有 Token 管理权限。</div>}

    {canManage && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}
      {notice && <div className="success-message admin-feedback">{notice}</div>}

      <section className="admin-panel">
        <div className="admin-panel-head"><h2>当前配置</h2></div>
        <div className="variable-status-grid">
          <div className="variable-status-item"><span>接口地址</span><code>{status?.baseUrl || "加载中…"}</code></div>
          <div className="variable-status-item">
            <span>Token</span>
            {status?.tokenConfigured ? <code>{status.maskedToken}</code> : <strong className="variable-status-warn">未配置</strong>}
          </div>
          <div className="variable-status-item">
            <span>预计失效时间</span>
            <strong className={isExpired ? "variable-status-warn" : ""}>{status?.expiresAtUtc ? formatTime(status.expiresAtUtc) : "未设置"}</strong>
          </div>
        </div>
        <div className="variable-form-actions">
          <button type="button" className="button button-outline" onClick={checkToken} disabled={!status?.tokenConfigured || checking || busy}>
            {checking ? "检测中…" : "手动检测 Token"}
          </button>
          {checkResult && <span className={checkResult.status === "valid" ? "success-message" : "inline-error"}>
            {checkResult.status === "valid" ? "检测成功" : "未能验证"}：{checkResult.message}（{formatTime(checkResult.checkedAtUtc)}）
          </span>}
        </div>
      </section>

      <section className="admin-panel">
        <div className="admin-panel-head"><h2>更新配置</h2></div>
        <form className="variable-form" onSubmit={save}>
          <label>新 Token
            <input type="password" value={token} autoComplete="new-password" maxLength={4096}
              placeholder={status?.tokenConfigured ? "留空表示保留当前 Token" : "请输入 Tushare Token"}
              onChange={(event) => setToken(event.target.value)} />
          </label>
          <label>预计失效时间
            <input type="datetime-local" value={expiresAt} onChange={(event) => setExpiresAt(event.target.value)} />
          </label>
          <p className="variable-hint">Tushare 测试接口不提供 Token 的准确失效日期；此时间由管理员维护，仅作提醒。留空并保存会清除失效时间。</p>
          <div className="variable-form-actions">
            <button type="submit" className="button button-lime" disabled={busy}>{busy ? "保存中…" : "保存配置"}</button>
          </div>
        </form>
      </section>
    </>}
  </div>;
}
