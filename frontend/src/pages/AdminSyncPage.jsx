import { useEffect, useRef, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { PAGE_SIZE_OPTIONS } from "../lib/format.js";
import { useAdminList } from "../hooks/use-admin-list.js";
import { AdminPermissionNotice, AdminSearchForm } from "../components/admin-ui.jsx";

const BEIJING_UTC_OFFSET_MINUTES = 8 * 60;

// 后端时间字段为 UTC 但未带时区标记，直接 new Date() 会被当成本地时间；
// 缺少 Z / 偏移量时按 UTC 解析，统一按北京时间显示。
const formatTime = (value) => {
  if (!value) return "—";
  const raw = typeof value === "string" && !/(Z|[+-]\d{2}:?\d{2})$/i.test(value) ? `${value}Z` : value;
  const date = new Date(raw);
  return Number.isNaN(date.getTime())
    ? "—"
    : date.toLocaleString("zh-CN", { hour12: false, timeZone: "Asia/Shanghai" });
};
// 表格内紧凑时间：MM-DD HH:mm（北京时间），完整值放到 title，避免撑宽列
const formatCompactTime = (value) => {
  if (!value) return "—";
  const raw = typeof value === "string" && !/(Z|[+-]\d{2}:?\d{2})$/i.test(value) ? `${value}Z` : value;
  const date = new Date(raw);
  if (Number.isNaN(date.getTime())) return "—";
  const bj = new Date(date.getTime() + BEIJING_UTC_OFFSET_MINUTES * 60 * 1000);
  const p = (n) => String(n).padStart(2, "0");
  return `${p(bj.getUTCMonth() + 1)}-${p(bj.getUTCDate())} ${p(bj.getUTCHours())}:${p(bj.getUTCMinutes())}`;
};
const shiftDailyRunTime = (value, offsetMinutes) => {
  const match = /^(\d{1,2}):(\d{2})/.exec(value ?? "");
  if (!match) return value ?? "";
  const totalMinutes = (Number(match[1]) * 60 + Number(match[2]) + offsetMinutes + 1440) % 1440;
  return `${String(Math.floor(totalMinutes / 60)).padStart(2, "0")}:${String(totalMinutes % 60).padStart(2, "0")}`;
};
const formatDuration = (ms) => {
  const v = Number(ms ?? 0);
  if (v < 1000) return `${v} ms`;
  return `${(v / 1000).toLocaleString("zh-CN", { maximumFractionDigits: 2 })} s`;
};

async function copyText(text) {
  const value = text ?? "";
  try {
    await navigator.clipboard.writeText(value);
    return true;
  } catch {
    try {
      const area = document.createElement("textarea");
      area.value = value;
      area.style.position = "fixed";
      area.style.top = "-1000px";
      area.style.opacity = "0";
      document.body.appendChild(area);
      area.select();
      const ok = document.execCommand("copy");
      document.body.removeChild(area);
      return ok;
    } catch {
      return false;
    }
  }
}

const buildRunErrorText = (run, logList = []) => {
  const lines = [];
  if (run) {
    lines.push(`任务：${run.jobDisplayName ?? run.jobKey ?? "-"}（${run.jobKey ?? "-"}）`);
    lines.push(`运行 ID：#${run.id}`);
    lines.push(`触发方式：${run.triggeredBy === "Manual" ? "手动" : "定时"}`);
    lines.push(`状态：${statusLabel(run.status)}`);
    lines.push(`开始时间：${formatTime(run.startedAtUtc)}`);
    lines.push(`结束时间：${formatTime(run.finishedAtUtc)}`);
    lines.push(`尝试次数：${run.attempt}`);
    lines.push(`耗时：${formatDuration(run.durationMs)}`);
    lines.push(`影响行数：${run.rowsAffected}`);
    lines.push("");
    lines.push("错误信息：");
    lines.push(run.errorMessage || "（无）");
  } else {
    lines.push("（未找到运行记录）");
  }
  lines.push("");
  lines.push(`---- 日志（共 ${logList.length} 条）----`);
  logList.forEach((log) => lines.push(`[${formatTime(log.createdAtUtc)}] ${log.level} ${log.message}`));
  return lines.join("\n");
};

const STATUS_BADGE = {
  Running: "sync-badge sync-badge-running",
  Success: "sync-badge sync-badge-success",
  Failed: "sync-badge sync-badge-failed"
};
const statusLabel = (s) => s === "Running" ? "运行中" : s === "Success" ? "成功" : s === "Failed" ? "失败" : s ?? "—";
const num = (value) => Number(value ?? 0).toLocaleString("zh-CN");

export default function AdminSyncPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("sync.manage");

  const [jobs, setJobs] = useState([]);
  const [stats, setStats] = useState(null);
  const [runJobFilter, setRunJobFilter] = useState("");

  const [selectedRunId, setSelectedRunId] = useState(null);
  const [logs, setLogs] = useState([]);
  const [logLoading, setLogLoading] = useState(false);

  // 错误日志弹窗：只看 WARN / ERROR 级别的日志，配合运行记录里的错误信息。
  const [errorRun, setErrorRun] = useState(null);
  const [errorRunLogs, setErrorRunLogs] = useState([]);
  const [errorLogsLoading, setErrorLogsLoading] = useState(false);

  const [dataJob, setDataJob] = useState(null);
  const [dataSearch, setDataSearch] = useState("");
  const [dataAppliedSearch, setDataAppliedSearch] = useState("");

  const [editingSchedule, setEditingSchedule] = useState(null);
  const [scheduleDraft, setScheduleDraft] = useState("");
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [reloadTick, setReloadTick] = useState(0);
  const [acting, setActing] = useState("");
  const [copiedKey, setCopiedKey] = useState("");

  // 运行记录与已同步数据是分页列表，分页/搜索/刷新状态交给公共 Hook；
  // 任务列表与统计来自另外两个接口，仍用自己的 reloadTick 触发刷新。
  const { data: runsData, items: runs, total: runsTotal, totalPages: runsTotalPages, page: runsPage, pageSize: runsPageSize, setPage: setRunsPage, setPageSize: setRunsPageSize, search: runsSearch, setSearch: setRunsSearch, submitSearch: submitRunsSearch, busy: runsBusy, error: runsError, reload: reloadRuns } = useAdminList({
    path: "/admin/sync/runs",
    enabled: canManage,
    filters: { jobKey: runJobFilter }
  });
  const { items: stockDataItems, total: stockDataTotal, totalPages: dataTotalPages, page: dataPage, setPage: setDataPage, error: dataError } = useAdminList({
    path: "/admin/sync/stock-basic",
    enabled: canManage && !!dataJob,
    filters: { search: dataAppliedSearch }
  });

  const refreshAll = () => { setReloadTick((tick) => tick + 1); reloadRuns(); };

  const logEndRef = useRef(null);

  // load jobs
  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    apiRequest("/admin/sync/jobs")
      .then((data) => { if (active) { setJobs(data ?? []); setError(""); } })
      .catch((e) => { if (active) setError(e.message); });
    return () => { active = false; };
  }, [canManage, reloadTick]);

  // load aggregate statistics (jobs + runs + dataset row counts)
  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    apiRequest("/admin/sync/stats")
      .then((data) => { if (active) { setStats(data); setError(""); } })
      .catch((e) => { if (active) setError(e.message); });
    return () => { active = false; };
  }, [canManage, reloadTick]);

  // auto refresh every 12s while on page
  useEffect(() => {
    if (!canManage) return undefined;
    const id = setInterval(() => refreshAll(), 12000);
    return () => clearInterval(id);
  }, [canManage]);

  const currentRun = selectedRunId ? runs.find((r) => r.id === selectedRunId) ?? null : null;
  const currentRunStatus = currentRun?.status;

  // log modal: load + refresh while running
  useEffect(() => {
    if (!selectedRunId) { setLogs([]); return undefined; }
    let active = true;
    let timer = null;
    const load = () => {
      setLogLoading(true);
      apiRequest(`/admin/sync/runs/${selectedRunId}/logs`)
        .then((data) => { if (active) { setLogs(data ?? []); setError(""); } })
        .catch((e) => { if (active) setError(e.message); })
        .finally(() => { if (active) setLogLoading(false); });
    };
    load();
    const run = runsData?.items?.find((r) => r.id === selectedRunId);
    if (run?.status === "Running") {
      timer = setInterval(() => { load(); refreshAll(); }, 3000);
    }
    return () => { active = false; if (timer) clearInterval(timer); };
  }, [selectedRunId, runsData]);

  useEffect(() => {
    if (logEndRef.current) logEndRef.current.scrollTop = logEndRef.current.scrollHeight;
  }, [logs]);

  // 错误日志弹窗打开时拉取该次运行的日志，只展示 WARN / ERROR。
  const errorRunId = errorRun?.id ?? null;
  useEffect(() => {
    if (!errorRunId) { setErrorRunLogs([]); return undefined; }
    let active = true;
    setErrorLogsLoading(true);
    apiRequest(`/admin/sync/runs/${errorRunId}/logs`)
      .then((data) => { if (active) { setErrorRunLogs(data ?? []); setError(""); } })
      .catch((e) => { if (active) setError(e.message); })
      .finally(() => { if (active) setErrorLogsLoading(false); });
    return () => { active = false; };
  }, [errorRunId]);

  const errorLogs = errorRunLogs.filter((log) => log.level !== "INFO");

  const anyRunning = jobs.some((j) => j.isRunning) || runs.some((r) => r.status === "Running");
  const displayError = error || runsError || dataError;
  const flashNotice = (msg) => { setNotice(msg); setTimeout(() => setNotice(""), 4000); };

  const copyWithFeedback = async (text, key) => {
    const ok = await copyText(text);
    if (!ok) { setError("复制失败，请手动选中日志内容复制。"); return; }
    setCopiedKey(key);
    setTimeout(() => setCopiedKey(""), 2000);
  };

  const runNow = async (jobKey, displayName) => {
    setActing(jobKey); setError("");
    try {
      await apiRequest(`/admin/sync/jobs/${encodeURIComponent(jobKey)}/run`, { method: "POST" });
      flashNotice(`已触发「${displayName}」同步，后台运行中…`);
      refreshAll();
    } catch (e) { setError(e.message); }
    finally { setActing(""); }
  };

  const retryRun = async (runId) => {
    setActing(`retry-${runId}`); setError("");
    try {
      await apiRequest(`/admin/sync/runs/${runId}/retry`, { method: "POST" });
      flashNotice("已发起重试，后台运行中…");
      setSelectedRunId(null);
      refreshAll();
    } catch (e) { setError(e.message); }
    finally { setActing(""); }
  };

  const toggleJob = async (job) => {
    setActing(`toggle-${job.jobKey}`);
    try {
      await apiRequest(`/admin/sync/jobs/${encodeURIComponent(job.jobKey)}/toggle`, { method: "POST" });
      refreshAll();
    } catch (e) { setError(e.message); }
    finally { setActing(""); }
  };

  const saveSchedule = async (jobKey) => {
    try {
      await apiRequest(`/admin/sync/jobs/${encodeURIComponent(jobKey)}/schedule`, {
        method: "POST",
        body: JSON.stringify({
          dailyRunAt: shiftDailyRunTime(scheduleDraft.trim(), -BEIJING_UTC_OFFSET_MINUTES)
        })
      });
      setEditingSchedule(null);
      flashNotice("北京时间调度时间已更新。");
      refreshAll();
    } catch (e) { setError(e.message); }
  };

  const startEditSchedule = (job) => {
    setScheduleDraft(shiftDailyRunTime(job.dailyRunAt, BEIJING_UTC_OFFSET_MINUTES));
    setEditingSchedule(job.jobKey);
  };

  return <div className="admin-shell sync-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · DATA SYNC</SectionLabel>
      <h1>数据同步管理</h1>
      <p>集中管理 Tushare 等外部接口的定时同步任务：查看执行状态与日志、手动触发、失败重试、启停与调整调度时间；时间均按北京时间显示和编辑。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="数据同步" deniedText="当前账户没有数据同步管理权限。如需开通，请联系管理员。" />

    {canManage && <>
      {displayError && <div className="inline-error admin-feedback">{displayError}</div>}
      {notice && <div className="success-message admin-feedback">{notice}</div>}
      {anyRunning && <div className="sync-running-banner">有同步任务正在运行，页面每 12 秒自动刷新。<button type="button" className="detail-link" onClick={refreshAll}>立即刷新</button></div>}

      {/* ---- Data statistics (above the tables) ---- */}
      <section className="sync-stats-section">
        <div className="admin-panel-head sync-stats-head">
          <h2>数据统计</h2>
          <span className="sync-stats-hint">
            最近运行 {formatTime(stats?.lastRunAtUtc)}
            {stats?.lastRunStatus ? ` · ${statusLabel(stats.lastRunStatus)}` : ""}
          </span>
        </div>
        <div className="orders-admin-stats sync-stats-cards">
          <div className="stat-card">
            <span>同步任务（启用 / 总数）</span>
            <strong>{stats?.jobEnabled ?? 0} / {stats?.jobTotal ?? 0}</strong>
            <small>停用 {stats?.jobDisabled ?? 0} 个</small>
          </div>
          <div className="stat-card">
            <span>运行中 / 运行记录</span>
            <strong>{stats?.jobRunning ?? 0} / {num(stats?.runTotal)}</strong>
            <small>手动 {num(stats?.manualRuns)} · 定时 {num(stats?.scheduledRuns)}</small>
          </div>
          <div className="stat-card">
            <span>运行成功 / 失败</span>
            <strong>{num(stats?.runSuccess)} / {num(stats?.runFailed)}</strong>
            <small>运行中 {num(stats?.runRunning)} · 累计影响 {num(stats?.totalRowsAffected)} 行</small>
          </div>
          <div className="stat-card">
            <span>累计数据行数</span>
            <strong>{num(stats?.datasetTotalRows)}</strong>
            <small>所有已同步数据行数总和</small>
          </div>
        </div>
      </section>

      {/* ---- Jobs ---- */}
      <div className="admin-panel">
        <div className="admin-panel-head">
          <h2>同步任务</h2>
          <button type="button" className="button button-outline" onClick={refreshAll}>刷新</button>
        </div>
        <div className="table-scroll">
          <table className="data-table sync-jobs-table">
            <thead>
              <tr>
                <th>任务</th><th>运行时</th><th>调度</th><th>下次运行</th><th>上次运行</th><th>状态</th><th>行数</th><th>操作</th>
              </tr>
            </thead>
            <tbody>
              {jobs.length === 0 && <tr><td colSpan={8} className="empty-state">暂无同步任务。</td></tr>}
              {jobs.map((job) => <tr key={job.jobKey}>
                <td title={job.jobKey}>
                  <div className="sync-job-name">{job.displayName}</div>
                </td>
                <td>{job.runtime === "python"
                  ? <span className="sync-runtime sync-runtime-python" title="由 Python 脚本实现">Python</span>
                  : <span className="sync-runtime" title="由 .NET 实现">.NET</span>}</td>
                <td>
                  {editingSchedule === job.jobKey ? (
                    <span className="sync-schedule-edit">
                      <input type="time" value={scheduleDraft} onChange={(e) => setScheduleDraft(e.target.value)} title="北京时间" />
                      <button type="button" className="button button-outline" onClick={() => saveSchedule(job.jobKey)}>保存</button>
                      <button type="button" className="detail-link" onClick={() => setEditingSchedule(null)}>取消</button>
                    </span>
                  ) : (
                    <button type="button" className="detail-link" onClick={() => startEditSchedule(job)} title="每天 {shiftDailyRunTime(job.dailyRunAt, BEIJING_UTC_OFFSET_MINUTES)}（北京时间），点击修改">
                      每天 {shiftDailyRunTime(job.dailyRunAt, BEIJING_UTC_OFFSET_MINUTES)}
                    </button>
                  )}
                </td>
                <td className="order-time-cell" title={formatTime(job.nextRunAtUtc)}>{formatCompactTime(job.nextRunAtUtc)}</td>
                <td className="order-time-cell" title={formatTime(job.lastStartedAtUtc)}>{formatCompactTime(job.lastStartedAtUtc)}</td>
                <td>
                  {job.isRunning
                    ? <span className="sync-badge sync-badge-running">运行中</span>
                    : job.lastStatus
                      ? <span className={STATUS_BADGE[job.lastStatus] ?? "sync-badge"}>{statusLabel(job.lastStatus)}</span>
                      : <span className="sync-badge">从未</span>}
                </td>
                <td>{job.lastRowsAffected ?? "—"}</td>
                <td className="sync-actions-cell">
                  <button type="button" className="button button-outline" disabled={acting === job.jobKey || job.isRunning}
                    onClick={() => runNow(job.jobKey, job.displayName)}>立即同步</button>
                  <button type="button" className="button button-outline" disabled={acting === `toggle-${job.jobKey}`}
                    onClick={() => toggleJob(job)}>{job.isEnabled ? "停用" : "启用"}</button>
                  {job.apiName === "stock_basic" && (
                    <button type="button" className="detail-link" onClick={() => { setDataJob(job.jobKey); setDataPage(1); setDataAppliedSearch(""); setDataSearch(""); }}>查看数据</button>
                  )}
                  {job.lastErrorMessage && <div className="sync-last-error" title={job.lastErrorMessage}>
                    <span>上次错误：{job.lastErrorMessage.slice(0, 60)}{job.lastErrorMessage.length > 60 ? "…" : ""}</span>
                    <button type="button" className="detail-link" onClick={() => copyWithFeedback(job.lastErrorMessage, `job-${job.jobKey}`)}>{copiedKey === `job-${job.jobKey}` ? "已复制" : "复制"}</button>
                  </div>}
                </td>
              </tr>)}
            </tbody>
          </table>
        </div>
      </div>

      {/* ---- Runs ---- */}
      <div className="admin-panel">
        <div className="admin-panel-head">
          <h2>运行历史</h2>
          <div className="sync-runs-tools">
            <AdminSearchForm
              value={runsSearch}
              onChange={setRunsSearch}
              onSubmit={submitRunsSearch}
              placeholder="搜索任务名或错误信息…"
              busy={runsBusy}
            />
            <label className="admin-page-size">任务
              <select value={runJobFilter} onChange={(e) => { setRunJobFilter(e.target.value); setRunsPage(1); }}>
                <option value="">全部任务</option>
                {jobs.map((j) => <option value={j.jobKey} key={j.jobKey}>{j.displayName}</option>)}
              </select>
            </label>
          </div>
        </div>
        <div className="table-scroll">
          <table className="data-table">
            <thead>
              <tr>
                <th>开始时间</th><th>任务</th><th>触发</th><th>状态</th><th>尝试</th><th>耗时</th><th>行数</th><th>错误</th><th>操作</th>
              </tr>
            </thead>
            <tbody>
              {runs.length === 0 && <tr><td colSpan={9} className="empty-state">暂无运行记录。</td></tr>}
              {runs.map((run) => <tr key={run.id}>
                <td className="order-time-cell">{formatTime(run.startedAtUtc)}</td>
                <td>{run.jobDisplayName ?? run.jobKey ?? "—"}</td>
                <td>{run.triggeredBy === "Manual" ? "手动" : "定时"}</td>
                <td><span className={STATUS_BADGE[run.status] ?? "sync-badge"}>{statusLabel(run.status)}</span></td>
                <td>{run.attempt}</td>
                <td className="order-time-cell">{formatDuration(run.durationMs)}</td>
                <td>{run.rowsAffected}</td>
                <td className="sync-error-cell" title={run.errorMessage ?? ""}>{run.errorMessage ? run.errorMessage.slice(0, 50) + (run.errorMessage.length > 50 ? "…" : "") : "—"}</td>
                <td>
                  <button type="button" className="detail-link" onClick={() => setSelectedRunId(run.id)}>日志</button>
                  {run.errorMessage && (
                    <button type="button" className="detail-link" onClick={() => setErrorRun(run)}>错误日志</button>
                  )}
                  {run.status === "Failed" && (
                    <button type="button" className="detail-link" disabled={acting === `retry-${run.id}`} onClick={() => retryRun(run.id)}>重试</button>
                  )}
                </td>
              </tr>)}
            </tbody>
          </table>
        </div>
        <div className="admin-pagination">
          <span className="admin-pagination-info">第 {runsPage} / {runsTotalPages} 页 · 共 {runsTotal} 条记录</span>
          <div className="admin-pagination-controls">
            <label className="admin-page-size">每页
              <select value={runsPageSize} onChange={(e) => setRunsPageSize(Number(e.target.value))}>
                {PAGE_SIZE_OPTIONS.map((s) => <option value={s} key={s}>{s}</option>)}
              </select>
            </label>
            <button type="button" className="button button-outline" onClick={() => setRunsPage((p) => Math.max(1, p - 1))} disabled={runsPage <= 1}>上一页</button>
            <button type="button" className="button button-outline" onClick={() => setRunsPage((p) => Math.min(runsTotalPages, p + 1))} disabled={runsPage >= runsTotalPages}>下一页</button>
          </div>
        </div>
      </div>
    </>}

    {/* ---- Error logs modal ---- */}
    {errorRun && <div className="modal-backdrop" onClick={() => setErrorRun(null)}>
      <div className="offer-modal sync-error-modal" onClick={(e) => e.stopPropagation()}>
        <div className="offer-modal-head">
          <strong>错误日志 · {errorRun.jobDisplayName ?? errorRun.jobKey} #{errorRun.id}</strong>
          <div className="modal-head-actions">
            <button type="button" className="button button-outline"
              onClick={() => copyWithFeedback(buildRunErrorText(errorRun, errorRunLogs), `error-${errorRun.id}`)}>
              {copiedKey === `error-${errorRun.id}` ? "已复制" : "复制"}
            </button>
            <button type="button" className="modal-close" onClick={() => setErrorRun(null)} aria-label="关闭">×</button>
          </div>
        </div>
        <div className="offer-modal-body">
          <div className="sync-error-meta">
            <span>状态：{statusLabel(errorRun.status)}</span>
            <span>触发：{errorRun.triggeredBy === "Manual" ? "手动" : "定时"}</span>
            <span>开始：{formatTime(errorRun.startedAtUtc)}</span>
            <span>耗时：{formatDuration(errorRun.durationMs)}</span>
            <span>尝试：{errorRun.attempt}</span>
          </div>
          <div className="sync-error-title">错误信息</div>
          <pre className="sync-error-text">{errorRun.errorMessage || "（无错误信息）"}</pre>
          <div className="sync-error-title">错误日志（{errorLogs.length} 条）</div>
          <div className="sync-log-list sync-error-log-list">
            {errorLogsLoading && <div className="empty-state">加载中…</div>}
            {!errorLogsLoading && errorLogs.length === 0 && <div className="empty-state">暂无错误日志，请查看上方错误信息。</div>}
            {errorLogs.map((log) => (
              <div className={`sync-log-line sync-log-${log.level.toLowerCase()}`} key={log.id}>
                <span className="sync-log-time">{formatTime(log.createdAtUtc)}</span>
                <span className="sync-log-level">{log.level}</span>
                <span className="sync-log-msg">{log.message}</span>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>}

    {/* ---- Logs modal ---- */}
    {selectedRunId && <div className="modal-backdrop" onClick={() => setSelectedRunId(null)}>
      <div className="offer-modal sync-log-modal" onClick={(e) => e.stopPropagation()}>
        <div className="offer-modal-head">
          <strong>运行日志 #{selectedRunId} {logLoading && <span className="sync-log-loading">刷新中…</span>}</strong>
          <div className="sync-log-head-actions">
            <button type="button" className="button button-outline"
              onClick={() => copyWithFeedback(buildRunErrorText(currentRun, logs), "logs")}>
              {copiedKey === "logs" ? "已复制" : currentRun?.status === "Failed" ? "复制错误日志" : "复制全部日志"}
            </button>
            <button type="button" className="modal-close" onClick={() => setSelectedRunId(null)} aria-label="关闭">×</button>
          </div>
        </div>
        <div className="offer-modal-body">
          <div className="sync-log-list" ref={logEndRef}>
            {logs.length === 0 && !logLoading && <div className="empty-state">暂无日志。</div>}
            {logs.map((log) => (
              <div className={`sync-log-line sync-log-${log.level.toLowerCase()}`} key={log.id}>
                <span className="sync-log-time">{formatTime(log.createdAtUtc)}</span>
                <span className="sync-log-level">{log.level}</span>
                <span className="sync-log-msg">{log.message}</span>
              </div>
            ))}
          </div>
          {(() => {
            return currentRunStatus === "Failed"
              ? <div className="sync-log-actions"><button type="button" className="button button-outline" disabled={acting === `retry-${selectedRunId}`} onClick={() => retryRun(selectedRunId)}>重试本次</button></div>
              : null;
          })()}
        </div>
      </div>
    </div>}

    {/* ---- Data preview modal ---- */}
    {dataJob && <div className="modal-backdrop" onClick={() => setDataJob(null)}>
      <div className="offer-modal sync-data-modal" onClick={(e) => e.stopPropagation()}>
        <div className="offer-modal-head">
          <strong>已同步数据 · {dataJob}</strong>
          <button type="button" className="modal-close" onClick={() => setDataJob(null)} aria-label="关闭">×</button>
        </div>
        <div className="offer-modal-body">
          <form className="orders-admin-search" onSubmit={(e) => { e.preventDefault(); setDataAppliedSearch(dataSearch.trim()); setDataPage(1); }}>
            <input type="search" value={dataSearch} onChange={(e) => setDataSearch(e.target.value)} placeholder="搜索代码 / 名称 / 拼音…" />
            <button type="submit" className="button button-outline">搜索</button>
          </form>
          <div className="table-scroll">
            <table className="data-table">
              <thead>
                <tr><th>代码</th><th>名称</th><th>市场</th><th>交易所</th><th>状态</th><th>上市日期</th><th>行业</th><th>同步时间</th></tr>
              </thead>
              <tbody>
                {stockDataItems.length === 0 && <tr><td colSpan={8} className="empty-state">暂无数据。</td></tr>}
                {stockDataItems.map((s) => <tr key={s.tsCode}>
                  <td><code>{s.tsCode}</code></td>
                  <td>{s.name ?? "—"}</td>
                  <td>{s.market ?? "—"}</td>
                  <td>{s.exchange ?? "—"}</td>
                  <td>{s.listStatus ?? "—"}</td>
                  <td className="order-time-cell">{s.listDate ?? "—"}</td>
                  <td>{s.industry ?? "—"}</td>
                  <td className="order-time-cell">{formatTime(s.syncedAtUtc)}</td>
                </tr>)}
              </tbody>
            </table>
          </div>
          <div className="admin-pagination">
            <span className="admin-pagination-info">第 {dataPage} / {dataTotalPages} 页 · 共 {stockDataTotal} 行</span>
            <div className="admin-pagination-controls">
              <button type="button" className="button button-outline" onClick={() => setDataPage((p) => Math.max(1, p - 1))} disabled={dataPage <= 1}>上一页</button>
              <button type="button" className="button button-outline" onClick={() => setDataPage((p) => Math.min(dataTotalPages, p + 1))} disabled={dataPage >= dataTotalPages}>下一页</button>
            </div>
          </div>
        </div>
      </div>
    </div>}
  </div>;
}
