import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const STATUS_BADGE = {
  Running: "sync-badge sync-badge-running",
  Success: "sync-badge sync-badge-success",
  Failed: "sync-badge sync-badge-failed"
};
const statusLabel = (s) => s === "Running" ? "运行中" : s === "Success" ? "成功" : s === "Failed" ? "失败" : s;

const formatTime = (value) => {
  if (!value) return "—";
  const raw = typeof value === "string" && !/(Z|[+-]\d{2}:?\d{2})$/i.test(value) ? `${value}Z` : value;
  const date = new Date(raw);
  return Number.isNaN(date.getTime()) ? "—" : date.toLocaleString("zh-CN", { hour12: false });
};

const formatDate = (value) => {
  if (!value) return "—";
  return value.length === 8 ? `${value.slice(0, 4)}-${value.slice(4, 6)}-${value.slice(6, 8)}` : value;
};

const num = (value) => Number(value ?? 0).toLocaleString("zh-CN");

export default function AdminDataMonitorPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canView = isAuthenticated && hasPermission("sync.manage");

  const [datasets, setDatasets] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [reloadTick, setReloadTick] = useState(0);

  useEffect(() => {
    if (!canView) return undefined;
    let active = true;
    setLoading(true);
    apiRequest("/admin/data-monitor/datasets")
      .then((result) => {
        if (!active) return;
        setDatasets(Array.isArray(result) ? result : []);
        setError("");
      })
      .catch((e) => { if (active) setError(e.message); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [canView, reloadTick]);

  const totalRows = datasets.reduce((sum, item) => sum + Number(item.totalCount ?? 0), 0);

  return <div className="admin-shell sync-admin-shell monitor-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · DATA MONITOR</SectionLabel>
      <h1>数据监控</h1>
      <p>查看「基础数据」各数据集的条数、最新数据日期与同步状态，点击数据集名称进入详情页。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问数据监控。</div>}
    {isAuthenticated && !canView && <div className="admin-message">当前账户没有数据监控权限。如需开通，请联系管理员。</div>}

    {canView && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}

      <div className="admin-panel-head monitor-toolbar">
        <h2>基础数据集总览</h2>
        <div className="monitor-actions">
          <span className="monitor-hint">{datasets.length} 个数据集 · 累计 {num(totalRows)} 行 · 数据来源 Tushare</span>
          <button type="button" className="button button-outline" disabled={loading} onClick={() => setReloadTick((t) => t + 1)}>
            {loading ? "刷新中…" : "刷新"}
          </button>
          <Link className="button button-outline" to="/admin/sync">去同步</Link>
        </div>
      </div>

      {loading && datasets.length === 0 && <div className="admin-loading">正在加载监控数据…</div>}

      <section className="admin-panel">
        <div className="table-scroll">
          <table className="data-table">
            <thead>
              <tr>
                <th>数据集</th>
                <th>数据表</th>
                <th>条数</th>
                <th>最新数据</th>
                <th>最近同步</th>
                <th>最近运行</th>
                <th>状态</th>
              </tr>
            </thead>
            <tbody>
              {datasets.length === 0 && !loading && <tr><td colSpan={7} className="empty-state">暂无数据集。</td></tr>}
              {datasets.map((item) => <tr key={item.key}>
                <td><Link className="detail-link" to={`/admin/data-monitor/${item.key}`}>{item.displayName}</Link></td>
                <td className="monitor-table-name">{item.tableName}</td>
                <td>{num(item.totalCount)}</td>
                <td className="order-time-cell" title={item.latestDateLabel}>{formatDate(item.latestDate)}</td>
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
      </section>
    </>}
  </div>;
}
