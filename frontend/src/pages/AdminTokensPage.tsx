import { useCallback, useEffect, useState } from "react";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { formatCount, formatMilliseconds, formatTime, toLocalInput } from "../lib/format";
import { AdminFeedback, AdminPagination, AdminPermissionNotice, PageSizeSelect, StatCards, AdminHeading } from "../components/admin-ui";
import { useAdminList } from "../hooks/use-admin-list";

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
  const [tushareRps, setTushareRps] = useState(2);
  const [checkResult, setCheckResult] = useState(null);
  const [busy, setBusy] = useState(false);
  const [checking, setChecking] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [onlyFailed, setOnlyFailed] = useState(false);

  // 理杏仁凭据
  const [lxStatus, setLxStatus] = useState(null);
  const [lxRps, setLxRps] = useState(2);
  const [lxToken, setLxToken] = useState("");
  const [lxAccount, setLxAccount] = useState("");
  const [lxPassword, setLxPassword] = useState("");
  const [lxBusy, setLxBusy] = useState(false);
  const [lxChecking, setLxChecking] = useState(false);
  const [lxCheckResult, setLxCheckResult] = useState(null);

  // 调用记录是独立分页列表；上面的 usage 统计来自 /admin/tokens，仍由自己的状态管理。
  const calls = useAdminList({
    path: "/admin/tokens/calls",
    enabled: canManage,
    initialPageSize: 10,
    filters: { onlyFailed: onlyFailed ? "true" : "" }
  });
  const { items: callItems, total: callsTotal, totalPages: callsTotalPages, page: callPage, pageSize: callPageSize, setPage: setCallPage, setPageSize: setCallPageSize, busy: callsBusy, error: callsError, reload: reloadCalls } = calls;

  const loadStatus = useCallback(async () => {
    const data = await apiRequest("/admin/tokens");
    setStatus(data);
    setExpiresAt(toLocalInput(data.expiresAtUtc));
    setTushareRps(data.requestsPerSecond ?? 2);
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
          setTushareRps(data.requestsPerSecond ?? 2);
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
          clearExpiry: !expiresAt,
          requestsPerSecond: Number(tushareRps)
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
      // 检测消耗一个配额位：结果已拿到就并行刷新计数与状态，避免串行等待拉长按钮转圈。
      await Promise.all([loadStatus(), reloadCalls()]);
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
      reloadCalls();
    } catch (requestError) {
      setError(requestError.message);
    }
  };

  const loadLixinger = useCallback(async () => {
    const data = await apiRequest("/admin/tokens/lixinger");
    setLxStatus(data);
    setLxRps(data.requestsPerSecond ?? 2);
    return data;
  }, []);

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    apiRequest("/admin/tokens/lixinger")
      .then((data) => {
        if (active) {
          setLxStatus(data);
          setLxRps(data.requestsPerSecond ?? 2);
        }
      })
      .catch(() => { });
    return () => { active = false; };
  }, [canManage]);

  const saveLixinger = async (event) => {
    event.preventDefault();
    setLxBusy(true);
    setError("");
    setNotice("");
    try {
      const data = await apiRequest("/admin/tokens/lixinger", {
        method: "PUT",
        body: JSON.stringify({
          token: lxToken.trim() || null,
          account: lxAccount.trim() || null,
          password: lxPassword || null,
          clearToken: false,
          clearAccount: false,
          clearPassword: false,
          requestsPerSecond: Number(lxRps)
        })
      });
      setLxStatus(data);
      setLxToken("");
      setLxAccount("");
      setLxPassword("");
      setNotice("理杏仁凭据已保存。");
      setLxCheckResult(null);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLxBusy(false);
    }
  };

  const checkLixinger = async () => {
    setLxChecking(true);
    setError("");
    try {
      setLxCheckResult(await apiRequest("/admin/tokens/lixinger/check", { method: "POST" }));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLxChecking(false);
    }
  };

  const isExpired = status?.expiresAtUtc && new Date(status.expiresAtUtc).getTime() <= Date.now();
  const usage = status?.usage;

  return <div className="admin-shell sync-admin-shell">
    <AdminHeading eyebrow="QUANTFOLD ADMIN · TOKEN MANAGEMENT" title={<>第三方Token管理</>} description={<>查看并管理第三方 API Token 的配置与调用状态。</>} backTo="/admin" />

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="第三方Token管理"
      deniedText="当前账户没有第三方Token管理权限。" />

    {canManage && <>
      <AdminFeedback error={error || callsError} notice={notice} />

      <section className="admin-panel">
        <div className="admin-panel-head"><h2>Tushare 开放平台</h2></div>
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
          <div className="variable-status-item">
            <span>访问频率上限</span>
            <strong>{status?.requestsPerSecond ?? 2} 次/秒</strong>
          </div>
        </div>
        <div className="variable-form-actions">
          <button type="button" className="button button-outline" onClick={checkToken} disabled={!status?.tokenConfigured || checking || busy}>
             {checking ? "检测中…" : "检测 Token"}
          </button>
          {checkResult && <span className={checkResult.status === "valid" ? "success-message" : "inline-error"}>
            {checkResult.status === "valid" ? "检测成功" : "未能验证"}：{checkResult.message}（{formatTime(checkResult.checkedAtUtc)}）
          </span>}
        </div>
      </section>

      <section className="admin-panel">
        <div className="admin-panel-head"><h2>理杏仁开放平台</h2></div>
        <div className="variable-status-grid">
          <div className="variable-status-item"><span>接口地址</span><code>{lxStatus?.baseUrl || "https://open.lixinger.com/api"}</code></div>
          <div className="variable-status-item">
            <span>Token</span>
            {lxStatus?.tokenConfigured ? <code>{lxStatus.maskedToken}</code> : <strong className="variable-status-warn">未配置</strong>}
          </div>
          <div className="variable-status-item">
            <span>登录账号</span>
            {lxStatus?.accountConfigured ? <code>{lxStatus.maskedAccount}</code> : <strong className="variable-status-warn">未配置</strong>}
          </div>
          <div className="variable-status-item">
            <span>登录密码</span>
            {lxStatus?.passwordConfigured ? <code>{lxStatus.maskedPassword}</code> : <strong className="variable-status-warn">未配置</strong>}
          </div>
          <div className="variable-status-item">
            <span>访问频率上限</span>
            <strong>{lxStatus?.requestsPerSecond ?? 2} 次/秒</strong>
          </div>
        </div>
        <div className="variable-form-actions">
          <button type="button" className="button button-outline" onClick={checkLixinger} disabled={!lxStatus?.tokenConfigured || lxChecking || lxBusy}>
             {lxChecking ? "检测中…" : "检测 Token"}
          </button>
          {lxCheckResult && <span className={lxCheckResult.status === "valid" ? "success-message" : "inline-error"}>
            {lxCheckResult.status === "valid" ? "检测成功" : "未能验证"}：{lxCheckResult.message}（{formatTime(lxCheckResult.checkedAtUtc)}）
          </span>}
        </div>
        <p className="variable-hint">cn/company 等数据接口只需 Token；登录账号与密码仅作凭据留存，当前同步任务不使用。</p>
      </section>

      <section className="admin-panel">
        <div className="admin-panel-head">
          <h2>调用统计</h2>
          <button type="button" className="button button-outline" onClick={refreshUsage} disabled={callsBusy}>
            刷新
          </button>
        </div>
        <StatCards items={[
          { label: "今日调用", value: formatCount(usage?.callsToday) },
          { label: "近 1 分钟", value: formatCount(usage?.callsLastMinute) },
          { label: "累计调用", value: formatCount(usage?.totalCalls) },
          { label: "今日失败", value: formatCount(usage?.failedToday) }
        ]} />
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
          <PageSizeSelect value={callPageSize} onChange={setCallPageSize} />
          <label className="logs-filter">结果
            <select value={onlyFailed ? "failed" : "all"} onChange={(event) => { setOnlyFailed(event.target.value === "failed"); setCallPage(1); }}>
              <option value="all">全部</option>
              <option value="failed">仅失败</option>
            </select>
          </label>
          <button type="button" className="button button-outline" onClick={refreshUsage} disabled={callsBusy}>刷新</button>
        </div>

        {callsBusy && <div className="admin-loading">正在加载调用记录…</div>}
        {!callsBusy && callItems.length === 0 && <div className="empty-state">暂无调用记录。</div>}

        {callItems.length > 0 && <>
          <div className="table-scroll">
            <table className="data-table">
              <thead>
                <tr><th>调用时间</th><th>接口</th><th>来源</th><th>结果</th><th>行数</th><th>耗时</th><th>错误</th></tr>
              </thead>
              <tbody>
                {callItems.map((call) => <tr key={call.id}>
                  <td className="order-time-cell">{formatTime(call.calledAtUtc)}</td>
                  <td><code>{call.apiName}</code></td>
                  <td>{call.source || "—"}</td>
                  <td>{call.success ? "成功" : <strong className="variable-status-warn">失败</strong>}</td>
                  <td>{formatCount(call.rows)}</td>
                  <td className="order-time-cell">{formatMilliseconds(call.durationMs)}</td>
                  <td className="logs-path-cell" title={call.errorMessage || ""}>{call.errorMessage || "—"}</td>
                </tr>)}
              </tbody>
            </table>
          </div>
          <AdminPagination info={`第 ${callPage} / ${callsTotalPages} 页 · 共 ${formatCount(callsTotal)} 次调用`}
            page={callPage} totalPages={callsTotalPages} busy={callsBusy} onPageChange={setCallPage} />
        </>}
      </section>

      <section className="admin-panel">
        <div className="admin-panel-head"><h2>更新 Tushare 配置</h2></div>
        <form className="variable-form" onSubmit={save}>
          <label>新 Token
            <input type="password" value={token} autoComplete="new-password" maxLength={4096}
              placeholder={status?.tokenConfigured ? "留空表示保留当前 Token" : "请输入 Tushare Token"}
              onChange={(event) => setToken(event.target.value)} />
          </label>
          <label>预计失效时间
            <input type="datetime-local" value={expiresAt} onChange={(event) => setExpiresAt(event.target.value)} />
          </label>
          <label>每秒访问次数
            <input type="number" min={1} max={100} step={1} value={tushareRps}
              onChange={(event) => setTushareRps(Number(event.target.value))} />
          </label>
          <p className="variable-hint">Tushare 测试接口不提供 Token 的准确失效日期；此时间由管理员维护，仅作提醒。留空并保存会清除失效时间。访问频率默认 2 次/秒，范围 1–100，保存后立即对所有同步任务生效。</p>
          <div className="variable-form-actions">
            <button type="submit" className="button button-lime" disabled={busy}>{busy ? "保存中…" : "保存配置"}</button>
          </div>
        </form>
      </section>

      <section className="admin-panel">
        <div className="admin-panel-head"><h2>更新理杏仁凭据</h2></div>
        <form className="variable-form" onSubmit={saveLixinger}>
          <label>Token
            <input type="password" value={lxToken} autoComplete="new-password" maxLength={4096}
              placeholder={lxStatus?.tokenConfigured ? "留空表示保留当前 Token" : "请输入理杏仁 Token"}
              onChange={(event) => setLxToken(event.target.value)} />
          </label>
          <label>登录账号
            <input type="text" value={lxAccount} autoComplete="off" maxLength={256}
              placeholder={lxStatus?.accountConfigured ? "留空表示保留当前账号" : "请输入理杏仁登录账号"}
              onChange={(event) => setLxAccount(event.target.value)} />
          </label>
          <label>登录密码
            <input type="password" value={lxPassword} autoComplete="new-password" maxLength={1024}
              placeholder={lxStatus?.passwordConfigured ? "留空表示保留当前密码" : "请输入理杏仁登录密码"}
              onChange={(event) => setLxPassword(event.target.value)} />
          </label>
          <label>每秒访问次数
            <input type="number" min={1} max={100} step={1} value={lxRps}
              onChange={(event) => setLxRps(Number(event.target.value))} />
          </label>
          <p className="variable-hint">凭据以密文形式保存、页面脱敏展示；留空的字段保留原值。如需清除，请到「系统变量」处理。访问频率默认 2 次/秒，范围 1–100，保存后立即对所有同步任务生效。</p>
          <div className="variable-form-actions">
            <button type="submit" className="button button-lime" disabled={lxBusy}>{lxBusy ? "保存中…" : "保存凭据"}</button>
          </div>
        </form>
      </section>
    </>}
  </div>;
}
