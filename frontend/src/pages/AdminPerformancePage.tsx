import { useEffect, useState } from "react";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { formatBeijingTime, formatCount, formatMilliseconds } from "../lib/format";
import { AdminConfirmDialog, AdminFeedback, AdminPagination, AdminPermissionNotice, AdminSearchForm, CollapseToggle, StatCards, AdminHeading } from "../components/admin-ui";
import { useEscapeKey } from "../hooks/use-escape-key";

const RANGES = [
  { value: "1h", label: "最近 1 小时", ms: 60 * 60 * 1000 },
  { value: "24h", label: "最近 24 小时", ms: 24 * 60 * 60 * 1000 },
  { value: "7d", label: "最近 7 天", ms: 7 * 24 * 60 * 60 * 1000 },
  { value: "30d", label: "最近 30 天", ms: 30 * 24 * 60 * 60 * 1000 }
];

const SORTS = [
  { value: "p95", label: "P95 耗时" },
  { value: "avg", label: "平均耗时" },
  { value: "max", label: "最大耗时" },
  { value: "p50", label: "P50 耗时" },
  { value: "count", label: "调用次数" }
];

const SLOW_MS = 1000;
const WARN_MS = 500;
const durationClass = (ms) => ms >= SLOW_MS ? "log-status-error" : ms >= WARN_MS ? "log-status-warn" : "";
const Duration = ({ value }) => <span className={durationClass(value)}>{formatMilliseconds(value)}</span>;

export default function AdminPerformancePage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("logs.manage");

  const [range, setRange] = useState("7d");
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [sortBy, setSortBy] = useState("p95");
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [endpointsCollapsed, setEndpointsCollapsed] = useState(false);
  const [slowCollapsed, setSlowCollapsed] = useState(false);
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [reloadTick, setReloadTick] = useState(0);
  const [clearing, setClearing] = useState(false);
  const [clearConfirmOpen, setClearConfirmOpen] = useState(false);
  const [clearError, setClearError] = useState("");
  const [notice, setNotice] = useState("");

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    const windowMs = RANGES.find((item) => item.value === range)?.ms ?? RANGES[2].ms;
    const query = new URLSearchParams({
      from: new Date(Date.now() - windowMs).toISOString(),
      search: appliedSearch,
      sortBy,
      page: String(page),
      pageSize: String(pageSize)
    });
    setLoading(true);
    setError("");
    // 性能页自身的查询不写入日志，避免刷新统计时产生新样本。
    apiRequest(`/admin/logs/performance?${query}`, { headers: { "X-Probe-Request": "1" } })
      .then((result) => { if (active) setData(result); })
      .catch((requestError) => { if (active) setError(requestError.message); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [canManage, range, appliedSearch, sortBy, page, pageSize, reloadTick]);

  useEscapeKey(clearConfirmOpen && !clearing, () => setClearConfirmOpen(false));

  const submitSearch = (value) => { setAppliedSearch(value); setPage(1); };
  const changeRange = (value) => { setRange(value); setPage(1); };
  const changeSort = (value) => { setSortBy(value); setPage(1); };

  const clearPerformanceData = async () => {
    setClearing(true);
    setClearError("");
    setNotice("");
    try {
      // 探测标识让清理请求和随后刷新统计的请求都不写入日志，避免清空后立刻产生新样本。
      const result = await apiRequest("/admin/logs/clear?olderThanDays=0", {
        method: "DELETE",
        headers: { "X-Probe-Request": "1" }
      });
      setNotice(`已清空 ${result.deleted} 条统计记录，后续请求将重新统计。`);
      setClearConfirmOpen(false);
      setPage(1);
      setReloadTick((tick) => tick + 1);
    } catch (requestError) {
      setClearError(requestError.message);
    } finally {
      setClearing(false);
    }
  };

  const summary = data?.summary;
  const endpoints = data?.endpoints ?? [];
  const slowRequests = data?.slowRequests ?? [];
  const total = data?.total ?? 0;
  const totalPages = data?.totalPages ?? 1;

  return <div className="admin-shell logs-admin-shell">
    <AdminHeading eyebrow="QUANTHUB ADMIN · RESPONSE PERFORMANCE" title={<>页面响应速度统计</>} description={<>按后端接口路由统计调用次数与耗时分布（P50 / P95 / P99 / 最大值），用于定位哪些页面或接口需要优化。页面数据均来自这些接口，静态资源不在统计范围内。</>} backTo="/admin" />

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="响应速度统计"
      deniedText="当前账户没有 API 日志管理权限。如需开通，请联系管理员。" />

    {canManage && <>
      <AdminFeedback error={error} notice={notice} />

      <StatCards items={[
        { label: "请求总数", value: formatCount(summary?.totalCalls) },
        { label: "平均耗时", value: formatMilliseconds(summary?.averageMs) },
        { label: "P95 耗时", value: formatMilliseconds(summary?.p95Ms) },
        { label: "P99 耗时", value: formatMilliseconds(summary?.p99Ms) },
        { label: "慢请求（≥1 秒）", value: formatCount(summary?.slowCalls) }
      ]} />

      <div className="logs-admin-toolbar">
        <AdminSearchForm value={search} onChange={setSearch} onSubmit={submitSearch}
          placeholder="搜索接口路径" busy={loading} />
        <div className="logs-admin-filters">
          <label className="logs-filter">时间范围
            <select value={range} onChange={(event) => changeRange(event.target.value)}>
              {RANGES.map((item) => <option key={item.value} value={item.value}>{item.label}</option>)}
            </select>
          </label>
          <label className="logs-filter">排序
            <select value={sortBy} onChange={(event) => changeSort(event.target.value)}>
              {SORTS.map((item) => <option key={item.value} value={item.value}>{item.label}</option>)}
            </select>
          </label>
          <button type="button" className="button button-outline" disabled={loading}
            onClick={() => setReloadTick((tick) => tick + 1)}>刷新</button>
          <button type="button" className="button button-outline log-clear-trigger" disabled={clearing || loading}
            onClick={() => { setClearError(""); setNotice(""); setClearConfirmOpen(true); }}>清空数据</button>
        </div>
      </div>

      {loading && <div className="admin-loading">正在加载性能统计…</div>}
      {!loading && data?.truncated && <p className="admin-empty">样本已达上限（20 万条），以下统计仅基于最近 20 万条日志。</p>}

      {!loading && endpoints.length === 0 && <div className="empty-state">当前时间范围内暂无请求记录。</div>}

      {!loading && endpoints.length > 0 && <section className="admin-panel">
        <div className="admin-panel-heading sync-jobs-panel-head">
          <h2>
            <CollapseToggle collapsed={endpointsCollapsed}
              onToggle={() => setEndpointsCollapsed((v) => !v)} label="按接口统计" />
            按接口统计
          </h2>
          <span className="admin-count">{total} 个路由 · 失败 {formatCount(summary?.failedCalls)} 次</span>
        </div>
        {!endpointsCollapsed && <>
          <div className="table-scroll">
            <table className="data-table">
              <thead>
                <tr>
                  <th>API接口</th><th>方法</th><th>调用次数</th><th>失败</th>
                  <th>平均</th><th>P50</th><th>P95</th><th>P99</th><th>最大</th><th>最近调用</th>
                </tr>
              </thead>
              <tbody>
                {endpoints.map((item) => <tr key={`${item.method} ${item.path}`}>
                  <td><code>{item.path}</code></td>
                  <td>{item.method}</td>
                  <td>{formatCount(item.calls)}</td>
                  <td>{formatCount(item.failedCalls)}</td>
                  <td><Duration value={item.averageMs} /></td>
                  <td><Duration value={item.p50Ms} /></td>
                  <td><Duration value={item.p95Ms} /></td>
                  <td><Duration value={item.p99Ms} /></td>
                  <td><Duration value={item.maxMs} /></td>
                  <td className="order-time-cell" title={formatBeijingTime(item.lastSeenAtUtc)}>
                    {formatBeijingTime(item.lastSeenAtUtc)}
                  </td>
                </tr>)}
              </tbody>
            </table>
          </div>
          <AdminPagination
            info={`第 ${data?.page ?? page} / ${totalPages} 页 · 共 ${total} 个路由`}
            page={data?.page ?? page}
            totalPages={totalPages}
            busy={loading}
            onPageChange={setPage}
            pageSize={pageSize}
            onPageSizeChange={(size) => { setPageSize(size); setPage(1); }}
          />
        </>}
      </section>}

      {!loading && slowRequests.length > 0 && <section className="admin-panel">
        <div className="admin-panel-heading sync-jobs-panel-head">
          <h2>
            <CollapseToggle collapsed={slowCollapsed}
              onToggle={() => setSlowCollapsed((v) => !v)} label="最慢请求" />
            最慢请求（Top {slowRequests.length}）
          </h2>
          <span className="admin-count">当前时间范围内耗时最高的单个请求</span>
        </div>
        {!slowCollapsed && <div className="table-scroll">
          <table className="data-table">
            <thead>
              <tr><th>时间</th><th>方法</th><th>API接口</th><th>参数</th><th>耗时</th><th>状态码</th><th>用户</th></tr>
            </thead>
            <tbody>
              {slowRequests.map((item) => <tr key={`${item.requestedAtUtc}-${item.path}-${item.durationMs}`}>
                <td className="order-time-cell">{formatBeijingTime(item.requestedAtUtc)}</td>
                <td>{item.method}</td>
                <td><code>{item.path}</code></td>
                <td><code className="logs-path-cell" title={item.queryString || ""}>{item.queryString && item.queryString !== "?" ? item.queryString : "—"}</code></td>
                <td><Duration value={item.durationMs} /></td>
                <td>{item.statusCode}</td>
                <td>{item.userEmail ?? "—"}</td>
              </tr>)}
            </tbody>
          </table>
        </div>}
      </section>}
    </>}

    <AdminConfirmDialog open={clearConfirmOpen} titleId="performance-clear-title"
      title="清空统计数据并重新统计？"
      description="将清空全部 API 日志（响应速度统计的数据来源），并丢弃后台尚未写入的日志记录。清空后从新的请求开始统计，历史数据无法恢复。"
      warning="API 日志管理页及登录记录中的相关历史也会一并清空，此操作不可撤销。"
      error={clearError} busy={clearing} busyLabel="清空中…" confirmLabel="确认清空"
      onConfirm={clearPerformanceData} onCancel={() => setClearConfirmOpen(false)} />
  </div>;
}
