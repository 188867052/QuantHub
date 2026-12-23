import { useEffect, useMemo, useState } from "react";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { AdminFeedback, AdminPermissionNotice, AdminPagination, StatCards, AdminHeading } from "../components/admin-ui";

const endpointKey = (endpoint) => `${endpoint.method} ${endpoint.route}`;
const RESULT_LABELS = {
  success: "正常",
  restricted: "权限受限",
  clientError: "接口有响应",
  failed: "异常",
  pending: "待测试",
  registered: "已注册 · 未执行"
};
const STATUS_FILTERS = [
  ["success", "正常"],
  ["restricted", "权限受限"],
  ["clientError", "4xx 响应"],
  ["failed", "异常"],
  ["pending", "待测试"],
  ["registered", "未执行"]
];

export default function AdminApiTestsPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canTest = isAuthenticated && hasPermission("system.monitor");
  const [endpoints, setEndpoints] = useState([]);
  const [results, setResults] = useState<Record<string, any>>({});
  const [search, setSearch] = useState("");
  const [selectedStatuses, setSelectedStatuses] = useState([]);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [loading, setLoading] = useState(false);
  const [running, setRunning] = useState(false);
  const [progress, setProgress] = useState({ done: 0, total: 0 });
  const [lastRunAt, setLastRunAt] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!canTest) return undefined;
    let active = true;
    setLoading(true);
    apiRequest("/admin/api-tests/endpoints")
      .then((data) => { if (active) { setEndpoints(data ?? []); setError(""); } })
      .catch((requestError) => { if (active) setError(requestError.message); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [canTest]);

  const runTests = async () => {
    const probeTargets = endpoints.filter((endpoint) => endpoint.canProbe);
    setRunning(true);
    setError("");
    setProgress({ done: 0, total: probeTargets.length });
    setLastRunAt(null);
    setResults(Object.fromEntries(endpoints.map((endpoint) => [
      endpointKey(endpoint),
      endpoint.canProbe
        ? { state: "pending", message: "等待检测", durationMs: null }
        : { state: "registered", message: endpoint.skipReason, durationMs: null }
    ])));

  // 低并发 + 每个请求后短暂让出，避免瞬时打满后端造成 P95 尖峰（几百个接口曾在 3 秒内涌入 507 个请求）。
  // X-Probe-Request 标识让后端跳过 ApiLog / 配额 / 调用记录，测试流量不污染统计、不产生写锁竞争。
  const setResult = (key, value) => setResults((current) => ({ ...current, [key]: value }));
  const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));
  let cursor = 0;
  let stopped = false;
  const worker = async () => {
    while (!stopped) {
      const index = cursor++;
      if (index >= probeTargets.length) return;
      const endpoint = probeTargets[index];
      const key = endpointKey(endpoint);
      const startedAt = performance.now();
      try {
        await apiRequest(endpoint.requestPath, { headers: { "X-Probe-Request": "1" } });
          if (!stopped) setResult(key, {
            state: "success",
            message: "GET 请求成功",
            durationMs: Math.round(performance.now() - startedAt)
          });
        } catch (requestError) {
          if (!stopped) {
            const state = requestError.status === 401 || requestError.status === 403
              ? "restricted"
              : requestError.status >= 400 && requestError.status < 500
                ? "clientError"
                : "failed";
            setResult(key, {
              state,
              message: requestError.message,
              statusCode: requestError.status ?? null,
              durationMs: Math.round(performance.now() - startedAt)
            });
          }
          if (requestError.status === 401) {
            stopped = true;
            for (const remaining of probeTargets.slice(index + 1)) {
              setResult(endpointKey(remaining), { state: "pending", message: "登录失效，检测已停止", durationMs: null });
            }
          }
        } finally {
          setProgress((current) => ({ done: current.done + 1, total: probeTargets.length }));
          // 每个请求之间插入微小间隔，削平突发流量；并发数已降低，这里让 SQLite 有时间处理写事务。
          if (!stopped) await sleep(60);
        }
      }
    };

    try {
      const concurrency = Math.min(3, probeTargets.length);
      await Promise.all(Array.from({ length: concurrency }, () => worker()));
      setLastRunAt(new Date().toISOString());
    } finally {
      setRunning(false);
    }
  };

  const summary = useMemo(() => {
    const values = Object.values(results);
    return {
      passed: values.filter((result) => result.state === "success").length,
      attention: values.filter((result) => ["restricted", "clientError", "failed"].includes(result.state)).length,
      registeredOnly: values.filter((result) => result.state === "registered").length
    };
  }, [results]);

  const canProbeCount = endpoints.filter((endpoint) => endpoint.canProbe).length;
  const statusCounts = useMemo(() => endpoints.reduce((counts, endpoint) => {
    const result = results[endpointKey(endpoint)];
    const state = result?.state ?? (endpoint.canProbe ? "pending" : "registered");
    counts[state] = (counts[state] ?? 0) + 1;
    return counts;
  }, {}), [endpoints, results]);
  const visibleEndpoints = useMemo(() => {
    const query = search.trim().toLowerCase();
    return endpoints.filter((endpoint) => {
      const result = results[endpointKey(endpoint)];
      const state = result?.state ?? (endpoint.canProbe ? "pending" : "registered");
      if (selectedStatuses.length > 0 && !selectedStatuses.includes(state)) return false;
      if (!query) return true;
      const searchable = [
        endpoint.method,
        endpoint.route,
        endpoint.requestPath,
        endpoint.skipReason,
        RESULT_LABELS[state],
        result?.message
      ].filter(Boolean).join(" ").toLowerCase();
      return searchable.includes(query);
    });
  }, [endpoints, results, search, selectedStatuses]);
  const toggleStatus = (status) => {
    setSelectedStatuses((current) => current.includes(status)
      ? current.filter((value) => value !== status)
      : [...current, status]);
    setPage(1);
  };
  const showAllStatuses = selectedStatuses.length === 0 || selectedStatuses.length === STATUS_FILTERS.length;

  // 接口清单与测试结果都在前端，分页按筛选后的结果本地计算；筛选条件变化时回到第 1 页。
  const totalPages = Math.max(1, Math.ceil(visibleEndpoints.length / pageSize));
  const safePage = Math.min(page, totalPages);
  const pagedEndpoints = useMemo(
    () => visibleEndpoints.slice((safePage - 1) * pageSize, safePage * pageSize),
    [visibleEndpoints, safePage, pageSize]
  );

  return <div className="admin-shell api-tests-shell">
    <AdminHeading eyebrow="QUANTHUB ADMIN · API DIAGNOSTICS" title={<>API 一键测试</>} description={<>枚举后端已注册 API，并逐个请求无副作用的 GET 接口。写操作和需要路径参数的接口只列出，不会自动执行。</>} backTo="/admin" />

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canTest} feature="API 测试" deniedText="当前账户没有系统监控权限。" />

    {canTest && <>
      <AdminFeedback error={error} />
      <section className="admin-panel">
        <div className="admin-panel-head">
          <div>
            <h2>接口检测</h2>
            <p className="api-tests-note">写操作不会执行；带路径参数或必填查询参数的 GET 需要人工提供测试数据。</p>
          </div>
          <button type="button" className="button button-lime" onClick={runTests}
            disabled={loading || running || canProbeCount === 0}>
            {running ? `检测中 ${progress.done}/${progress.total}` : "一键测试"}
          </button>
        </div>

        <StatCards className="api-tests-stats" items={[
          { label: "已发现 API", value: endpoints.length },
          { label: "可安全调用", value: canProbeCount },
          { label: "检测正常", value: summary.passed },
          { label: "需关注", value: summary.attention }
        ]} />
        {lastRunAt && <p className="api-tests-last-run">最近检测：{new Date(lastRunAt).toLocaleString("zh-CN", { hour12: false })} · 仅检测当前登录用户可访问的接口</p>}

        <div className="api-tests-toolbar">
          <label className="search-field api-tests-search">
            <span aria-hidden="true">⌕</span>
            <input type="search" value={search} onChange={(event) => { setSearch(event.target.value); setPage(1); }}
              placeholder="搜索方法、路由、状态或说明…" aria-label="搜索 API 接口" />
          </label>
          <div className="api-tests-status-filters" role="group" aria-label="按检测状态筛选">
            <button type="button" className={showAllStatuses ? "filter-pill on" : "filter-pill"}
              aria-pressed={showAllStatuses} onClick={() => { setSelectedStatuses([]); setPage(1); }}>
              全部 <span>{endpoints.length}</span>
            </button>
            {STATUS_FILTERS.map(([status, label]) => {
              const active = selectedStatuses.includes(status);
              return <button type="button" key={status} className={active ? "filter-pill on" : "filter-pill"}
                aria-pressed={active} onClick={() => toggleStatus(status)}>
                {label} <span>{statusCounts[status] ?? 0}</span>
              </button>;
            })}
          </div>
        </div>

        <div className="table-scroll">
          <table className="data-table api-tests-table">
            <thead><tr><th>方法</th><th>路由</th><th>检测结果</th><th>耗时</th><th>说明</th></tr></thead>
            <tbody>
              {loading && endpoints.length === 0 && <tr><td colSpan={5} className="empty-state">正在读取 API 清单…</td></tr>}
              {!loading && endpoints.length === 0 && <tr><td colSpan={5} className="empty-state">没有发现可检测的 API。</td></tr>}
              {!loading && endpoints.length > 0 && visibleEndpoints.length === 0 && <tr><td colSpan={5} className="empty-state">没有匹配的接口，请调整搜索内容或状态筛选。</td></tr>}
              {pagedEndpoints.map((endpoint) => {
                const result = results[endpointKey(endpoint)];
                const state = result?.state ?? (endpoint.canProbe ? "pending" : "registered");
                return <tr key={endpointKey(endpoint)}>
                  <td><span className={`api-method-badge api-method-${endpoint.method.toLowerCase()}`}>{endpoint.method}</span></td>
                  <td><code>{endpoint.route}</code></td>
                  <td><span className={`api-test-badge api-test-${state}`}>{RESULT_LABELS[state]}</span></td>
                  <td>{result?.durationMs == null ? "—" : `${result.durationMs} ms`}</td>
                  <td className="api-tests-message">{result?.message ?? (endpoint.canProbe ? "安全 GET，可自动检测" : endpoint.skipReason)}</td>
                </tr>;
              })}
            </tbody>
          </table>
        </div>
        {endpoints.length > 0 && <AdminPagination
          info={`第 ${safePage} / ${totalPages} 页 · 共 ${visibleEndpoints.length} 个接口`}
          page={safePage}
          totalPages={totalPages}
          onPageChange={setPage}
          pageSize={pageSize}
          onPageSizeChange={(size) => { setPageSize(size); setPage(1); }}
        />}
        {summary.registeredOnly > 0 && <p className="api-tests-note">另有 {summary.registeredOnly} 个接口只确认了路由注册，未发送业务请求。</p>}
      </section>
    </>}
  </div>;
}
