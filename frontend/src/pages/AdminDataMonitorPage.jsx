import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest, toQuery } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { formatCount, formatTime } from "../lib/format.js";
import { STATUS_BADGE, formatTradeDate, statusLabel } from "../lib/data-monitor.js";
import {
  AdminFeedback, AdminPagination, AdminPermissionNotice, AdminSearchForm
} from "../components/admin-ui.jsx";

const EMPTY_PAGE = {
  items: [], total: 0, totalRows: 0, page: 1, pageSize: 20, totalPages: 1, categories: []
};

export default function AdminDataMonitorPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canView = isAuthenticated && hasPermission("sync.manage");

  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [category, setCategory] = useState("all");
  const [pageData, setPageData] = useState(EMPTY_PAGE);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [reloadTick, setReloadTick] = useState(0);

  useEffect(() => {
    if (!canView) return undefined;
    let active = true;
    setLoading(true);
    const query = toQuery({ page, pageSize, search: appliedSearch, category });
    apiRequest(`/admin/data-monitor/datasets?${query}`)
      .then((result) => {
        if (!active) return;
        setPageData(result && Array.isArray(result.items) ? result : EMPTY_PAGE);
        setError("");
      })
      .catch((e) => { if (active) setError(e.message); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [canView, page, pageSize, appliedSearch, category, reloadTick]);

  const submitSearch = (value) => {
    setAppliedSearch(value);
    setPage(1);
  };

  const changeCategory = (value) => {
    setCategory(value);
    setPage(1);
  };

  return <div className="admin-shell sync-admin-shell monitor-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · DATA MONITOR</SectionLabel>
      <h1>数据监控</h1>
      <p>查看各数据集的条数、最新数据日期与同步状态，点击数据集名称进入详情页。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canView} feature="数据监控" />

    {canView && <>
      <AdminFeedback error={error} />

      <div className="admin-panel-head monitor-toolbar">
        <h2>数据集总览</h2>
        <div className="monitor-actions">
          <span className="monitor-hint">{pageData.total} 个数据集 · 累计 {formatCount(pageData.totalRows)} 行 · 数据来源 Tushare</span>
          <button type="button" className="button button-outline" disabled={loading} onClick={() => setReloadTick((t) => t + 1)}>
            {loading ? "刷新中…" : "刷新"}
          </button>
          <Link className="button button-outline" to="/admin/sync">去同步</Link>
        </div>
      </div>

      <div className="monitor-filters">
        <AdminSearchForm
          value={search}
          onChange={setSearch}
          onSubmit={submitSearch}
          placeholder="搜索数据集名称、表名或分类…"
          busy={loading}
        />
        <label className="admin-page-size">分类
          <select value={category} onChange={(event) => changeCategory(event.target.value)}>
            <option value="all">全部分类</option>
            {(pageData.categories ?? []).map((item) => (
              <option value={item.category} key={item.category}>{item.category}（{item.count}）</option>
            ))}
          </select>
        </label>
      </div>

      <section className="admin-panel">
        <div className="table-scroll">
          <table className="data-table">
            <thead>
              <tr>
                <th>数据集</th>
                <th>分类</th>
                <th>数据表</th>
                <th>列数</th>
                <th>条数</th>
                <th>最新数据</th>
                <th>最近同步</th>
                <th>最近运行</th>
                <th>状态</th>
              </tr>
            </thead>
            <tbody>
              {pageData.items.length === 0 && !loading && <tr><td colSpan={9} className="empty-state">暂无数据集。</td></tr>}
              {pageData.items.map((item) => <tr key={item.key}>
                <td><Link className="detail-link" to={`/admin/data-monitor/${item.key}`}>{item.displayName}</Link></td>
                <td className="monitor-muted">{item.category}</td>
                <td className="monitor-table-name">{item.tableName}</td>
                <td>{formatCount(item.columnCount)}</td>
                <td>{formatCount(item.totalCount)}</td>
                <td className="order-time-cell" title={item.latestDateLabel}>{formatTradeDate(item.latestDate)}</td>
                <td className="order-time-cell">{formatTime(item.lastSyncedAtUtc)}</td>
                <td className="order-time-cell">{formatTime(item.lastRunAtUtc)}</td>
                <td>
                  {item.lastStatus
                    ? <span className={STATUS_BADGE[item.lastStatus] ?? "sync-badge"}>{statusLabel(item.lastStatus)}</span>
                    : <span className="monitor-muted">未运行</span>}
                </td>
              </tr>)}
            </tbody>
          </table>
        </div>
        <AdminPagination
          info={`第 ${pageData.page} / ${pageData.totalPages} 页 · 共 ${pageData.total} 个数据集`}
          page={pageData.page}
          totalPages={pageData.totalPages}
          busy={loading}
          onPageChange={setPage}
          pageSize={pageSize}
          onPageSizeChange={(size) => { setPageSize(size); setPage(1); }}
        />
      </section>
    </>}
  </div>;
}
