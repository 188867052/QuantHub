import { useCallback, useEffect, useState } from "react";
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

const formatCount = (value) => Number(value ?? 0).toLocaleString("zh-CN");

const formatDuration = (value) => (value == null ? "—" : `${Number(value).toLocaleString("zh-CN")} ms`);

/** Quota line: shows the configured limit and what is left, or how to configure it. */
function LimitText({ limit, remaining, variableName }) {
  if (!limit) return <span className="variable-hint">未设置上限（可在系统变量 {variableName} 配置）</span>;
  return <span>上限 {formatCount(limit)} 次 · 剩余 <strong>{formatCount(remaining ?? 0)}</strong> 次</span>;
}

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
  const [callPage, setCallPage] = useState(1);
  const [callPageSize, setCallPageSize] = useState(10);
  const [onlyFailed, setOnlyFailed] = useState(false);
  const [calls, setCalls] = useState({ items: [], total: 0, page: 1, pageSize: 10 });
  const [callsBusy, setCallsBusy] = useState(false);
  const [reloadKey, setReloadKey] = useState(0);

  const loadStatus = useCallback(async () => {
    const data = await apiRequest("/admin/tokens");
    setStatus(data);
    setExpiresAt(toLocalInput(data.expiresAtUtc));
    return data;
  }, []);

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

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    setCallsBusy(true);
    const params = new URLSearchParams({ page: String(callPage), pageSize: String(callPageSize) });
    if (onlyFailed) params.set("onlyFailed", "true");
    apiRequest(`/admin/tokens/calls?${params.toString()}`)
      .then((data) => { if (active) setCalls(data); })
      .catch((requestError) => { if (active) setError(requestError.message); })
      .finally(() => { if (active) setCallsBusy(false); });
    return () => { active = false; };
  }, [canManage, callPage, callPageSize, onlyFailed, reloadKey]);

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
      // A manual check consumes one call quota slot, so refresh the counters.
      await loadStatus();
      setReloadKey((key) => key + 1);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setChecking(false);
    }
  };

  const refreshUsage = async () => {
    setError("");
    try {
      await loadStatus();
      setReloadKey((key) => key + 1);
    } catch (requestError) {
      setError(requestError.message);
    }
  };

  const isExpired = status?.expiresAtUtc && new Date(status.expiresAtUtc).getTime() <= Date.now();
  const usage = status?.usage;
  const totalPages = Math.max(1, Math.ceil((calls.total ?? 0) / (calls.pageSize || callPageSize)));

  return <div className="admin-shell sync-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · TOKEN MANAGEMENT</SectionLabel>
      <h1>Token 管理</h1>
      <p>管理 Tushare 访问凭据、预计失效时间，并查看接口调用次数与配额消耗。</p>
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
        <div className="admin-panel-head">
          <h2>调用统计</h2>
          <button type="button" className="button button-outline" onClick={refreshUsage} disabled={callsBusy}>
            刷新
          </button>
        </div>
        <div className="orders-admin-stats">
          <div className="stat-card"><span>今日调用</span><strong>{formatCount(usage?.callsToday)}</strong></div>
          <div className="stat-card"><span>近 1 分钟</span><strong>{formatCount(usage?.callsLastMinute)}</strong></div>
          <div className="stat-card"><span>累计调用</span><strong>{formatCount(usage?.totalCalls)}</strong></div>
          <div className="stat-card"><span>今日失败</span><strong>{formatCount(usage?.failedToday)}</strong></div>
        </div>
        <div className="variable-status-grid">
          <div className="variable-status-item">
            <span>今日配额（北京时间 0 点重置）</span>
            <strong><LimitText limit={usage?.dailyLimit} remaining={usage?.remainingToday} variableName="Tushare.DailyCallLimit" /></strong>
          </div>
          <div className="variable-status-item">
            <span>每分钟配额</span>
            <strong><LimitText limit={usage?.minuteLimit} remaining={usage?.remainingLastMinute} variableName="Tushare.MinuteCallLimit" /></strong>
          </div>
          <div className="variable-status-item">
            <span>近 1 小时 / 最近调用</span>
            <strong>{formatCount(usage?.callsLastHour)} 次 · {formatTime(usage?.lastCalledAtUtc)}</strong>
          </div>
        </div>

        {usage?.apiBreakdown?.length > 0 && <div className="table-scroll">
          <table className="data-table">
            <thead>
              <tr><th>接口</th><th>今日调用</th><th>失败</th><th>最近调用</th></tr>
            </thead>
            <tbody>
              {usage.apiBreakdown.map((item) => <tr key={item.apiName}>
                <td><code>{item.apiName}</code></td>
                <td>{formatCount(item.todayCalls)}</td>
                <td>{formatCount(item.failedCalls)}</td>
                <td className="order-time-cell">{formatTime(item.lastCalledAtUtc)}</td>
              </tr>)}
            </tbody>
          </table>
        </div>}
      </section>

      <section className="admin-panel">
        <div className="admin-panel-head"><h2>最近调用记录</h2></div>
        <div className="logs-admin-actions">
          <label className="admin-page-size">每页
            <select value={callPageSize} onChange={(event) => { setCallPageSize(Number(event.target.value)); setCallPage(1); }}>
              {[10, 20, 50].map((size) => <option key={size} value={size}>{size}</option>)}
            </select>
          </label>
          <label className="logs-filter">结果
            <select value={onlyFailed ? "failed" : "all"} onChange={(event) => { setOnlyFailed(event.target.value === "failed"); setCallPage(1); }}>
              <option value="all">全部</option>
              <option value="failed">仅失败</option>
            </select>
          </label>
          <button type="button" className="button button-outline" onClick={refreshUsage} disabled={callsBusy}>刷新</button>
        </div>

        {callsBusy && <div className="admin-loading">正在加载调用记录…</div>}
        {!callsBusy && calls.items.length === 0 && <div className="empty-state">暂无调用记录。</div>}

        {calls.items.length > 0 && <>
          <div className="table-scroll">
            <table className="data-table">
              <thead>
                <tr><th>调用时间</th><th>接口</th><th>来源</th><th>结果</th><th>行数</th><th>耗时</th><th>错误</th></tr>
              </thead>
              <tbody>
                {calls.items.map((call) => <tr key={call.id}>
                  <td className="order-time-cell">{formatTime(call.calledAtUtc)}</td>
                  <td><code>{call.apiName}</code></td>
                  <td>{call.source || "—"}</td>
                  <td>{call.success ? "成功" : <strong className="variable-status-warn">失败</strong>}</td>
                  <td>{formatCount(call.rows)}</td>
                  <td className="order-time-cell">{formatDuration(call.durationMs)}</td>
                  <td className="logs-path-cell" title={call.errorMessage || ""}>{call.errorMessage || "—"}</td>
                </tr>)}
              </tbody>
            </table>
          </div>
          <div className="admin-pagination">
            <span className="admin-pagination-info">第 {calls.page} / {totalPages} 页 · 共 {formatCount(calls.total)} 次调用</span>
            <div className="admin-pagination-controls">
              <button type="button" className="button button-outline" onClick={() => setCallPage((value) => Math.max(1, value - 1))} disabled={callPage <= 1 || callsBusy}>上一页</button>
              <button type="button" className="button button-outline" onClick={() => setCallPage((value) => Math.min(totalPages, value + 1))} disabled={callPage >= totalPages || callsBusy}>下一页</button>
            </div>
          </div>
        </>}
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
