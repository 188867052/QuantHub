import { useEffect, useMemo, useRef, useState } from "react";
import { useSearchParams } from "react-router-dom";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import {
  formatBeijingTime, formatCompactBeijingTime, formatCount, formatDuration
} from "../lib/format";
import { statusLabel } from "../lib/data-monitor";
import { SyncRunStatus } from "../lib/enums";
import { copyText } from "../lib/clipboard";
import { useAdminList } from "../hooks/use-admin-list";
import { useCopiedKey, useFlashNotice } from "../hooks/use-flash-notice";
import { AdminFeedback, AdminModal, AdminPagination, AdminPermissionNotice, AdminSearchForm, CollapseToggle, AdminHeading } from "../components/admin-ui";
import { useAdminSort } from "../components/admin-sort";
import { StatusBadge } from "../components/status-badge";

const BEIJING_UTC_OFFSET_MINUTES = 8 * 60;

// 任务来源按 jobKey 前缀区分：tushare.* / lixinger.*，其余归为其他。
const sourceOf = (job) => {
  const key = (job?.jobKey ?? "").toLowerCase();
  if (key.startsWith("tushare.")) return "tushare";
  if (key.startsWith("lixinger.")) return "lixinger";
  return "other";
};
const SOURCE_FILTERS = [
  ["all", "全部"], ["tushare", "Tushare"], ["lixinger", "理杏仁"]
];

// 三张表的列白名单：任务列表本地排序，运行记录与数据预览把排序参数传给后端。
const JOB_SORT_FIELDS = [
  ["job", "任务"], ["runtime", "运行时"], ["schedule", "调度"],
  ["next", "下次运行"], ["last", "上次运行"], ["status", "状态"], ["rows", "行数"]
];
const RUN_SORT_FIELDS = [
  ["time", "开始时间"], ["job", "任务"], ["trigger", "触发"], ["status", "状态"],
  ["attempt", "尝试"], ["duration", "耗时"], ["rows", "行数"]
];
const DATA_SORT_FIELDS = [
  ["code", "代码"], ["name", "名称"], ["market", "市场"], ["exchange", "交易所"],
  ["status", "状态"], ["listDate", "上市日期"], ["industry", "行业"], ["synced", "同步时间"]
];
const DEFAULT_RUN_SORT_DIR = { time: "desc", duration: "desc", rows: "desc", attempt: "desc" };

const toTime = (value) => {
  if (!value) return null;
  const time = Date.parse(value);
  return Number.isNaN(time) ? null : time;
};

const jobSortValue = (job, field) => {
  switch (field) {
    case "job": return job.displayName ?? job.jobKey ?? "";
    case "runtime": return job.runtime ?? "";
    case "schedule": return job.dailyRunAt ?? "";
    case "next": return toTime(job.nextRunAtUtc);
    case "last": return toTime(job.lastStartedAtUtc);
    case "status": return job.isRunning ? SyncRunStatus.Running : job.lastStatus ?? "";
    case "rows": return job.lastRowsAffected == null ? null : Number(job.lastRowsAffected);
    default: return null;
  }
};

// 任务列表在前端全量持有，按点击的列本地排序；空值统一排在最后。
const sortJobRows = (rows, field, direction) => {
  if (!field) return rows;
  const factor = direction === "asc" ? 1 : -1;
  return [...rows].sort((left, right) => {
    const a = jobSortValue(left, field);
    const b = jobSortValue(right, field);
    if (a == null && b == null) return 0;
    if (a == null) return 1;
    if (b == null) return -1;
    if (typeof a === "number" && typeof b === "number") return (a - b) * factor;
    return String(a).localeCompare(String(b), "zh-CN") * factor;
  });
};

const shiftDailyRunTime = (value, offsetMinutes) => {
  const match = /^(\d{1,2}):(\d{2})/.exec(value ?? "");
  if (!match) return value ?? "";
  const totalMinutes = (Number(match[1]) * 60 + Number(match[2]) + offsetMinutes + 1440) % 1440;
  return `${String(Math.floor(totalMinutes / 60)).padStart(2, "0")}:${String(totalMinutes % 60).padStart(2, "0")}`;
};
const buildRunErrorText = (run, logList = []) => {
  const lines = [];
  if (run) {
    lines.push(`任务：${run.jobDisplayName ?? run.jobKey ?? "-"}（${run.jobKey ?? "-"}）`);
    lines.push(`运行 ID：#${run.id}`);
    lines.push(`触发方式：${run.triggeredBy === "Manual" ? "手动" : "定时"}`);
    lines.push(`状态：${statusLabel(run.status)}`);
    lines.push(`开始时间：${formatBeijingTime(run.startedAtUtc)}`);
    lines.push(`结束时间：${formatBeijingTime(run.finishedAtUtc)}`);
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
  logList.forEach((log) => lines.push(`[${formatBeijingTime(log.createdAtUtc)}] ${log.level} ${log.message}`));
  return lines.join("\n");
};

export default function AdminSyncPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("sync.manage");

  const [searchParams] = useSearchParams();
  // 数据监控详情页的「去同步」会带 ?job=<jobKey> 跳过来，直接定位到对应任务。
  const jobParam = searchParams.get("job") ?? "";
  const [jobs, setJobs] = useState([]);
  const [jobSearch, setJobSearch] = useState(jobParam);
  const [sourceFilter, setSourceFilter] = useState("all");
  const [jobsCollapsed, setJobsCollapsed] = useState(false);
  const [jobsPage, setJobsPage] = useState(1);
  const [jobsPageSize, setJobsPageSize] = useState(10);
  const [stats, setStats] = useState(null);
  const [runJobFilter, setRunJobFilter] = useState("");

  const [selectedRunId, setSelectedRunId] = useState(null);
  const [logs, setLogs] = useState([]);
  const [logLoading, setLogLoading] = useState(false);

  // 错误日志弹窗：只看 WARN / ERROR 级别的日志，配合运行记录里的错误信息。
  const [errorRun, setErrorRun] = useState(null);
  const [errorRunLogs, setErrorRunLogs] = useState([]);
  const [errorLogsLoading, setErrorLogsLoading] = useState(false);

  // 任务列表「上次错误」弹窗：只展示该任务最近一次的错误信息。
  const [errorJob, setErrorJob] = useState(null);

  const [dataJob, setDataJob] = useState(null);
  const [dataSearch, setDataSearch] = useState("");
  const [dataAppliedSearch, setDataAppliedSearch] = useState("");

  const [editingSchedule, setEditingSchedule] = useState(null);
  const [scheduleDraft, setScheduleDraft] = useState("");
  const [error, setError] = useState("");
  const [notice, flash, setNotice] = useFlashNotice();
  const [reloadTick, setReloadTick] = useState(0);
  const [acting, setActing] = useState("");
  const [copiedKey, markCopied] = useCopiedKey(2000);
  // 批量启停：范围（搜索结果 / 当前页 / 已启用 / 未启用）与进行中的动作
  const [bulkScope, setBulkScope] = useState("all");
  const [bulkActing, setBulkActing] = useState("");

  // 任务列表用本地排序，点击表头后回到第 1 页。
  const jobSort = useAdminSort({ fields: JOB_SORT_FIELDS, initialField: "", resetPage: () => setJobsPage(1) });
  const runSort = useAdminSort({ fields: RUN_SORT_FIELDS, defaultDirections: DEFAULT_RUN_SORT_DIR });
  const dataSort = useAdminSort({ fields: DATA_SORT_FIELDS, initialField: "code", initialDirection: "asc" });

  // 运行记录与已同步数据是分页列表，分页/搜索/刷新状态交给公共 Hook；
  // 任务列表与统计来自另外两个接口，仍用自己的 reloadTick 触发刷新。
  const { items: runs, total: runsTotal, totalPages: runsTotalPages, page: runsPage, pageSize: runsPageSize, setPage: setRunsPage, setPageSize: setRunsPageSize, search: runsSearch, setSearch: setRunsSearch, submitSearch: submitRunsSearch, busy: runsBusy, error: runsError, reload: reloadRuns } = useAdminList({
    path: "/admin/sync/runs",
    enabled: canManage,
    filters: { jobKey: runJobFilter, sortBy: runSort.sortBy, sortDir: runSort.sortDir }
  });
  const { items: stockDataItems, total: stockDataTotal, totalPages: dataTotalPages, page: dataPage, setPage: setDataPage, error: dataError } = useAdminList({
    path: "/admin/sync/stock-basic",
    enabled: canManage && !!dataJob,
    filters: { search: dataAppliedSearch, sortBy: dataSort.sortBy, sortDir: dataSort.sortDir }
  });
  runSort.bindPageReset(() => setRunsPage(1));
  dataSort.bindPageReset(() => setDataPage(1));

  const refreshAll = () => { setReloadTick((tick) => tick + 1); reloadRuns(); };
  const refreshAllRef = useRef(refreshAll);
  refreshAllRef.current = refreshAll;

  const logEndRef = useRef(null);

  // URL 参数变化时同步搜索框：支持从详情页跳转，也支持浏览器前进/后退切换数据集。
  useEffect(() => {
    if (!jobParam) return;
    setJobSearch(jobParam);
    setJobsPage(1);
  }, [jobParam]);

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
    if (currentRunStatus === SyncRunStatus.Running) {
      timer = setInterval(() => { load(); refreshAllRef.current(); }, 3000);
    }
    return () => { active = false; if (timer) clearInterval(timer); };
  }, [selectedRunId, currentRunStatus]);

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

  const sourceCounts = useMemo(() => {
    const counts = { all: jobs.length, tushare: 0, lixinger: 0, other: 0 };
    for (const job of jobs) counts[sourceOf(job)] += 1;
    return counts;
  }, [jobs]);

  const filteredJobs = useMemo(() => {
    const term = jobSearch.trim().toLowerCase();
    return jobs.filter((job) => {
      if (sourceFilter !== "all" && sourceOf(job) !== sourceFilter) return false;
      if (!term) return true;
      return `${job.displayName} ${job.jobKey} ${job.apiName ?? ""} ${job.runtime ?? ""} ${statusLabel(job.lastStatus)}`
        .toLowerCase().includes(term);
    });
  }, [jobs, jobSearch, sourceFilter]);

  // 任务列表在前端全量持有，分页/每页条数均为本地计算；搜索、排序或每页条数变化时回到第 1 页。
  const jobsTotalPages = Math.max(1, Math.ceil(filteredJobs.length / jobsPageSize));
  const jobsSafePage = Math.min(jobsPage, jobsTotalPages);
  const sortedJobs = useMemo(
    () => sortJobRows(filteredJobs, jobSort.sortBy, jobSort.sortDir),
    [filteredJobs, jobSort.sortBy, jobSort.sortDir]
  );
  const pagedJobs = useMemo(
    () => sortedJobs.slice((jobsSafePage - 1) * jobsPageSize, jobsSafePage * jobsPageSize),
    [sortedJobs, jobsSafePage, jobsPageSize]
  );
  const changeJobSearch = (value) => { setJobSearch(value); setJobsPage(1); };
  const changeSourceFilter = (value) => { setSourceFilter(value); setJobsPage(1); };

  const anyRunning = jobs.some((j) => j.isRunning) || runs.some((r) => r.status === SyncRunStatus.Running);
  const displayError = error || runsError || dataError;

  const copyWithFeedback = async (text, key) => {
    const ok = await copyText(text);
    if (!ok) { setError("复制失败，请手动选中日志内容复制。"); return; }
    markCopied(key);
  };

  const runNow = async (jobKey, displayName) => {
    setActing(jobKey); setError("");
    try {
      await apiRequest(`/admin/sync/jobs/${encodeURIComponent(jobKey)}/run`, { method: "POST" });
      flash(`已触发「${displayName}」同步，后台运行中…`);
      refreshAll();
    } catch (e) { setError(e.message); }
    finally { setActing(""); }
  };

  const stopJob = async (job) => {
    setActing(`stop-${job.jobKey}`); setError("");
    try {
      await apiRequest(`/admin/sync/jobs/${encodeURIComponent(job.jobKey)}/stop`, { method: "POST" });
      flash(`已发送停止指令，「${job.displayName}」将尽快终止。`);
      refreshAll();
    } catch (e) { setError(e.message); }
    finally { setActing(""); }
  };

  const stopRun = async (run) => {
    if (!run.jobKey) return;
    setActing(`stop-run-${run.id}`); setError("");
    try {
      await apiRequest(`/admin/sync/jobs/${encodeURIComponent(run.jobKey)}/stop`, { method: "POST" });
      flash(`已发送停止指令，运行 #${run.id} 将尽快终止。`);
      refreshAll();
    } catch (e) { setError(e.message); }
    finally { setActing(""); }
  };

  const retryRun = async (runId) => {
    setActing(`retry-${runId}`); setError("");
    try {
      await apiRequest(`/admin/sync/runs/${runId}/retry`, { method: "POST" });
      flash("已发起重试，后台运行中…");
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

  // 批量启停范围：搜索结果 / 当前页 / 已启用 / 未启用（启用状态按当前搜索结果统计）。
  const enabledCounts = useMemo(() => ({
    enabled: filteredJobs.filter((j) => j.isEnabled).length,
    disabled: filteredJobs.filter((j) => !j.isEnabled).length
  }), [filteredJobs]);
  const bulkTargetJobs = bulkScope === "page" ? pagedJobs
    : bulkScope === "enabled" ? filteredJobs.filter((j) => j.isEnabled)
    : bulkScope === "disabled" ? filteredJobs.filter((j) => !j.isEnabled)
    : filteredJobs;
  const bulkScopeLabel = bulkScope === "page" ? "当前页"
    : bulkScope === "enabled" ? "已启用"
    : bulkScope === "disabled" ? "未启用"
    : "搜索结果";
  const bulkSetEnabled = async (isEnabled) => {
    if (bulkTargetJobs.length === 0) return;
    const label = bulkScopeLabel;
    const action = isEnabled ? "启用" : "禁用";
    setBulkActing(action); setError("");
    try {
      const result = await apiRequest("/admin/sync/jobs/bulk-enabled", {
        method: "POST",
        body: JSON.stringify({ jobKeys: bulkTargetJobs.map((j) => j.jobKey), isEnabled })
      });
      flash(`已${action} ${result?.changed ?? 0} 个任务（${label} ${bulkTargetJobs.length} 个）。`);
      refreshAll();
    } catch (e) { setError(e.message); }
    finally { setBulkActing(""); }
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
      flash("北京时间调度时间已更新。");
      refreshAll();
    } catch (e) { setError(e.message); }
  };

  const startEditSchedule = (job) => {
    setScheduleDraft(shiftDailyRunTime(job.dailyRunAt, BEIJING_UTC_OFFSET_MINUTES));
    setEditingSchedule(job.jobKey);
  };

  return <div className="admin-shell sync-admin-shell">
    <AdminHeading eyebrow="QUANTFOLD ADMIN · DATA SYNC" title={<>数据同步管理</>} description={<>集中管理 Tushare 等外部接口的定时同步任务：查看执行状态与日志、手动触发、运行中立即停止、失败重试、启停与调整调度时间；时间均按北京时间显示和编辑。</>} backTo="/admin" />

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="数据同步" deniedText="当前账户没有数据同步管理权限。如需开通，请联系管理员。" />

    {canManage && <>
      <AdminFeedback error={displayError} notice={notice} />
      {anyRunning && <div className="sync-running-banner">有同步任务正在运行，页面每 12 秒自动刷新。<button type="button" className="detail-link" onClick={refreshAll}>立即刷新</button></div>}

      {/* ---- Data statistics (above the tables) ---- */}
      <section className="sync-stats-section">
        <div className="admin-panel-head sync-stats-head">
          <h2>数据统计</h2>
          <span className="sync-stats-hint">
            最近运行 {formatBeijingTime(stats?.lastRunAtUtc)}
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
            <strong>{stats?.jobRunning ?? 0} / {formatCount(stats?.runTotal)}</strong>
            <small>手动 {formatCount(stats?.manualRuns)} · 定时 {formatCount(stats?.scheduledRuns)}</small>
          </div>
          <div className="stat-card">
            <span>运行成功 / 失败</span>
            <strong>{formatCount(stats?.runSuccess)} / {formatCount(stats?.runFailed)}</strong>
            <small>运行中 {formatCount(stats?.runRunning)} · 累计影响 {formatCount(stats?.totalRowsAffected)} 行</small>
          </div>
          <div className="stat-card">
            <span>累计数据行数</span>
            <strong>{formatCount(stats?.datasetTotalRows)}</strong>
            <small>所有已同步数据行数总和</small>
          </div>
        </div>
      </section>

      {/* ---- Jobs ---- */}
      <div className="admin-panel">
        <div className="admin-panel-head sync-jobs-panel-head">
          <h2>
            <CollapseToggle collapsed={jobsCollapsed} onToggle={() => setJobsCollapsed((v) => !v)} label="同步任务" />
            同步任务 <span className="sync-jobs-count">{jobSearch.trim() ? `${filteredJobs.length} / ${jobs.length}` : jobs.length}</span>
          </h2>
          <div className="sync-jobs-tools">
            <input type="search" className="sync-jobs-search" value={jobSearch}
              onChange={(e) => changeJobSearch(e.target.value)}
              placeholder="搜索任务名 / 标识 / 状态…" aria-label="搜索同步任务" />
            <div className="sync-source-filters" role="group" aria-label="按数据来源筛选">
              {SOURCE_FILTERS.map(([value, label]) => (
                <button type="button" key={value}
                  className={sourceFilter === value ? "filter-pill on" : "filter-pill"}
                  aria-pressed={sourceFilter === value}
                  onClick={() => changeSourceFilter(value)}>
                  {label} <span>{sourceCounts[value] ?? 0}</span>
                </button>
              ))}
            </div>
            <label className="admin-page-size" title="选择批量操作的范围">范围
              <select value={bulkScope} onChange={(e) => setBulkScope(e.target.value)} aria-label="批量操作范围">
                <option value="all">搜索结果（{filteredJobs.length}）</option>
                <option value="page">当前页（{pagedJobs.length}）</option>
                <option value="enabled">已启用（{enabledCounts.enabled}）</option>
                <option value="disabled">未启用（{enabledCounts.disabled}）</option>
              </select>
            </label>
            <button type="button" className="button button-outline sync-bulk-enable"
              disabled={!!bulkActing || bulkTargetJobs.length === 0}
              onClick={() => bulkSetEnabled(true)}
              title={`一键启用${bulkScopeLabel}任务（${bulkTargetJobs.length} 个）`}>
              {bulkActing === "启用" ? "启用中…" : "一键启用"}
            </button>
            <button type="button" className="button button-outline sync-bulk-disable"
              disabled={!!bulkActing || bulkTargetJobs.length === 0}
              onClick={() => bulkSetEnabled(false)}
              title={`一键禁用${bulkScopeLabel}任务（${bulkTargetJobs.length} 个）`}>
              {bulkActing === "禁用" ? "禁用中…" : "一键禁用"}
            </button>
            <button type="button" className="button button-outline" onClick={refreshAll}>刷新</button>
          </div>
        </div>
        {!jobsCollapsed && <>
        <div className="table-scroll">
          <table className="data-table sync-jobs-table">
            <thead>
              <tr>
                {jobSort.sortHeader("job", "任务")}
                {jobSort.sortHeader("runtime", "运行时")}
                {jobSort.sortHeader("schedule", "调度")}
                {jobSort.sortHeader("next", "下次运行")}
                {jobSort.sortHeader("last", "上次运行")}
                {jobSort.sortHeader("status", "状态")}
                {jobSort.sortHeader("rows", "行数")}
                <th>操作</th>
              </tr>
            </thead>
            <tbody>
              {jobs.length === 0 && <tr><td colSpan={8} className="empty-state">暂无同步任务。</td></tr>}
              {jobs.length > 0 && filteredJobs.length === 0 && <tr><td colSpan={8} className="empty-state">没有匹配的同步任务。</td></tr>}
              {pagedJobs.map((job) => <tr key={job.jobKey}>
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
                <td className="order-time-cell" title={formatBeijingTime(job.nextRunAtUtc)}>{formatCompactBeijingTime(job.nextRunAtUtc)}</td>
                <td className="order-time-cell" title={formatBeijingTime(job.lastStartedAtUtc)}>{formatCompactBeijingTime(job.lastStartedAtUtc)}</td>
                <td>
                  {job.isRunning
                    ? <span className="sync-badge sync-badge-running">运行中</span>
                    : job.lastStatus
                      ? <StatusBadge status={job.lastStatus} />
                      : <span className="sync-badge">从未</span>}
                </td>
                <td>{job.lastRowsAffected ?? "—"}</td>
                <td className="sync-actions-cell">
                  {job.isRunning
                    ? <button type="button" className="button button-outline sync-stop-button"
                        disabled={acting === `stop-${job.jobKey}`}
                        onClick={() => stopJob(job)}>
                        {acting === `stop-${job.jobKey}` ? "停止中…" : "立即停止"}
                      </button>
                    : <button type="button" className="button button-outline" disabled={acting === job.jobKey}
                        onClick={() => runNow(job.jobKey, job.displayName)}>立即同步</button>}
                  <button type="button" className="button button-outline" disabled={acting === `toggle-${job.jobKey}`}
                    onClick={() => toggleJob(job)}>{job.isEnabled ? "停用" : "启用"}</button>
                  {job.apiName === "stock_basic" && (
                    <button type="button" className="detail-link" onClick={() => { setDataJob(job.jobKey); setDataPage(1); setDataAppliedSearch(""); setDataSearch(""); }}>查看数据</button>
                  )}
                  {job.lastErrorMessage && (
                    <button type="button" className="detail-link" onClick={() => setErrorJob(job)}>错误</button>
                  )}
                </td>
              </tr>)}
            </tbody>
          </table>
        </div>
        <AdminPagination
          info={`第 ${jobsSafePage} / ${jobsTotalPages} 页 · 共 ${filteredJobs.length} 个任务`}
          page={jobsSafePage}
          totalPages={jobsTotalPages}
          onPageChange={setJobsPage}
          pageSize={jobsPageSize}
          onPageSizeChange={(size) => { setJobsPageSize(size); setJobsPage(1); }}
          pageSizeInControls
        />
        </>}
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
                {runSort.sortHeader("time", "开始时间")}
                {runSort.sortHeader("job", "任务")}
                {runSort.sortHeader("trigger", "触发")}
                {runSort.sortHeader("status", "状态")}
                {runSort.sortHeader("attempt", "尝试")}
                {runSort.sortHeader("duration", "耗时")}
                {runSort.sortHeader("rows", "行数")}
                <th>操作</th>
              </tr>
            </thead>
            <tbody>
              {runs.length === 0 && <tr><td colSpan={8} className="empty-state">暂无运行记录。</td></tr>}
              {runs.map((run) => <tr key={run.id}>
                <td className="order-time-cell">{formatBeijingTime(run.startedAtUtc)}</td>
                <td>{run.jobDisplayName ?? run.jobKey ?? "—"}</td>
                <td>{run.triggeredBy === "Manual" ? "手动" : "定时"}</td>
                <td><StatusBadge status={run.status} /></td>
                <td>{run.attempt}</td>
                <td className="order-time-cell">{formatDuration(run.durationMs)}</td>
                <td>{run.rowsAffected}</td>
                <td>
                  {run.status === SyncRunStatus.Running && (
                    <button type="button" className="detail-link sync-stop-link" disabled={acting === `stop-run-${run.id}`}
                      onClick={() => stopRun(run)}>{acting === `stop-run-${run.id}` ? "停止中…" : "停止"}</button>
                  )}
                  <button type="button" className="detail-link" onClick={() => setSelectedRunId(run.id)}>日志</button>
                  {run.errorMessage && (
                    <button type="button" className="detail-link" onClick={() => setErrorRun(run)}>错误日志</button>
                  )}
                  {run.status === SyncRunStatus.Failed && (
                    <button type="button" className="detail-link" disabled={acting === `retry-${run.id}`} onClick={() => retryRun(run.id)}>重试</button>
                  )}
                </td>
              </tr>)}
            </tbody>
          </table>
        </div>
        <AdminPagination
          info={`第 ${runsPage} / ${runsTotalPages} 页 · 共 ${runsTotal} 条记录`}
          page={runsPage}
          totalPages={runsTotalPages}
          onPageChange={setRunsPage}
          pageSize={runsPageSize}
          onPageSizeChange={setRunsPageSize}
          pageSizeInControls
        />
      </div>
    </>}

    {/* ---- Error logs modal ---- */}
    {errorRun && <AdminModal
      title={<>错误日志 · {errorRun.jobDisplayName ?? errorRun.jobKey} #{errorRun.id}</>}
      className="sync-error-modal"
      onClose={() => setErrorRun(null)}
      headActions={<button type="button" className="button button-outline"
        onClick={() => copyWithFeedback(buildRunErrorText(errorRun, errorRunLogs), `error-${errorRun.id}`)}>
        {copiedKey === `error-${errorRun.id}` ? "已复制" : "复制"}
      </button>}>
      <div className="sync-error-meta">
        <span>状态：{statusLabel(errorRun.status)}</span>
        <span>触发：{errorRun.triggeredBy === "Manual" ? "手动" : "定时"}</span>
        <span>开始：{formatBeijingTime(errorRun.startedAtUtc)}</span>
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
            <span className="sync-log-time">{formatBeijingTime(log.createdAtUtc)}</span>
            <span className="sync-log-level">{log.level}</span>
            <span className="sync-log-msg">{log.message}</span>
          </div>
        ))}
      </div>
    </AdminModal>}

    {/* ---- Job last-error modal ---- */}
    {errorJob && <AdminModal
      title={<>上次错误 · {errorJob.displayName ?? errorJob.jobKey}</>}
      className="sync-error-modal"
      onClose={() => setErrorJob(null)}
      headActions={<button type="button" className="button button-outline"
        onClick={() => copyWithFeedback(errorJob.lastErrorMessage, `job-error-${errorJob.jobKey}`)}>
        {copiedKey === `job-error-${errorJob.jobKey}` ? "已复制" : "复制"}
      </button>}>
      <div className="sync-error-title">错误信息</div>
      <pre className="sync-error-text">{errorJob.lastErrorMessage || "（无错误信息）"}</pre>
    </AdminModal>}

    {/* ---- Logs modal ---- */}
    {selectedRunId && <AdminModal
      title={<>运行日志 #{selectedRunId} {logLoading && <span className="sync-log-loading">刷新中…</span>}</>}
      className="sync-log-modal"
      onClose={() => setSelectedRunId(null)}
      headActions={<button type="button" className="button button-outline"
        onClick={() => copyWithFeedback(buildRunErrorText(currentRun, logs), "logs")}>
        {copiedKey === "logs" ? "已复制" : currentRun?.status === SyncRunStatus.Failed ? "复制错误日志" : "复制全部日志"}
      </button>}>
      <div className="sync-log-list" ref={logEndRef}>
        {logs.length === 0 && !logLoading && <div className="empty-state">暂无日志。</div>}
        {logs.map((log) => (
          <div className={`sync-log-line sync-log-${log.level.toLowerCase()}`} key={log.id}>
            <span className="sync-log-time">{formatBeijingTime(log.createdAtUtc)}</span>
            <span className="sync-log-level">{log.level}</span>
            <span className="sync-log-msg">{log.message}</span>
          </div>
        ))}
      </div>
      {currentRunStatus === SyncRunStatus.Failed && <div className="sync-log-actions">
        <button type="button" className="button button-outline" disabled={acting === `retry-${selectedRunId}`}
          onClick={() => retryRun(selectedRunId)}>重试本次</button>
      </div>}
    </AdminModal>}

    {/* ---- Data preview modal ---- */}
    {dataJob && <AdminModal
      title={<>已同步数据 · {dataJob}</>}
      className="sync-data-modal"
      onClose={() => setDataJob(null)}>
      <AdminSearchForm
        value={dataSearch}
        onChange={setDataSearch}
        onSubmit={(value) => { setDataAppliedSearch(value); setDataPage(1); }}
        placeholder="搜索代码 / 名称 / 拼音…"
      />
      <div className="table-scroll">
        <table className="data-table">
          <thead>
            <tr>
              {dataSort.sortHeader("code", "代码")}
              {dataSort.sortHeader("name", "名称")}
              {dataSort.sortHeader("market", "市场")}
              {dataSort.sortHeader("exchange", "交易所")}
              {dataSort.sortHeader("status", "状态")}
              {dataSort.sortHeader("listDate", "上市日期")}
              {dataSort.sortHeader("industry", "行业")}
              {dataSort.sortHeader("synced", "同步时间")}
            </tr>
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
              <td className="order-time-cell">{formatBeijingTime(s.syncedAtUtc)}</td>
            </tr>)}
          </tbody>
        </table>
      </div>
      <AdminPagination
        info={`第 ${dataPage} / ${dataTotalPages} 页 · 共 ${stockDataTotal} 行`}
        page={dataPage}
        totalPages={dataTotalPages}
        onPageChange={setDataPage}
      />
    </AdminModal>}
  </div>;
}
