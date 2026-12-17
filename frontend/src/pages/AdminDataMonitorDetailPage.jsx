import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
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

const formatDuration = (ms) => {
  const value = Number(ms ?? 0);
  return value < 1000 ? `${value} ms` : `${(value / 1000).toLocaleString("zh-CN", { maximumFractionDigits: 2 })} s`;
};

const num = (value) => Number(value ?? 0).toLocaleString("zh-CN");

function BarList({ items, emptyText }) {
  if (!items || items.length === 0) return <div className="empty-state">{emptyText}</div>;
  const max = Math.max(...items.map((item) => item.count), 1);
  return <ul className="monitor-bars">
    {items.map((item) => <li key={item.name}>
      <span className="monitor-bar-label" title={item.name}>{item.name}</span>
      <span className="monitor-bar-track">
        <span className="monitor-bar-fill" style={{ width: `${Math.max(2, Math.round((item.count / max) * 100))}%` }} />
      </span>
      <span className="monitor-bar-count">{num(item.count)}</span>
    </li>)}
  </ul>;
}

export default function AdminDataMonitorDetailPage() {
  const { datasetKey } = useParams();
  const { isAuthenticated, hasPermission } = useAuth();
  const canView = isAuthenticated && hasPermission("sync.manage");

  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [reloadTick, setReloadTick] = useState(0);

  useEffect(() => {
    if (!canView) return undefined;
    let active = true;
    setLoading(true);
    apiRequest(`/admin/data-monitor/datasets/${datasetKey}`)
      .then((result) => { if (active) { setData(result); setError(""); } })
      .catch((e) => { if (active) { setError(e.message); setData(null); } })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [canView, datasetKey, reloadTick]);

  return <div className="admin-shell sync-admin-shell monitor-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · DATA MONITOR</SectionLabel>
      <h1>{data?.displayName ?? "数据集监控"}</h1>
      <p>数据表 {data?.tableName ?? "—"} · 同步任务 {data?.jobKey ?? "—"} · 数据来源 Tushare {data?.key ?? ""}</p>
      <p className="orders-admin-back"><Link to="/admin/data-monitor">← 返回数据监控</Link></p>
    </div>

    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问数据监控。</div>}
    {isAuthenticated && !canView && <div className="admin-message">当前账户没有数据监控权限。如需开通，请联系管理员。</div>}

    {canView && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}

      <div className="admin-panel-head monitor-toolbar">
        <h2>同步概况</h2>
        <div className="monitor-actions">
          {data?.lastStatus && <span className={STATUS_BADGE[data.lastStatus] ?? "sync-badge"}>最近运行：{statusLabel(data.lastStatus)}</span>}
          {data && !data.isEnabled && <span className="sync-badge sync-badge-failed">任务已停用</span>}
          <button type="button" className="button button-outline" disabled={loading} onClick={() => setReloadTick((t) => t + 1)}>
            {loading ? "刷新中…" : "刷新"}
          </button>
          <Link className="button button-outline" to="/admin/sync">去同步</Link>
        </div>
      </div>

      {loading && !data && <div className="admin-loading">正在加载监控数据…</div>}

      {data && <>
        <div className="orders-admin-stats monitor-stats">
          <div className="stat-card">
            <span>总条数</span>
            <strong>{num(data.totalCount)}</strong>
          </div>
          <div className="stat-card">
            <span>{data.latestDateLabel && data.latestDateLabel !== "—" ? data.latestDateLabel : "最新数据日期"}</span>
            <strong className="monitor-time">{formatDate(data.latestDate)}</strong>
          </div>
          <div className="stat-card">
            <span>最近同步</span>
            <strong className="monitor-time">{formatTime(data.lastSyncedAtUtc)}</strong>
          </div>
          <div className="stat-card">
            <span>最近运行</span>
            <strong className="monitor-time">{formatTime(data.lastRunAtUtc)}</strong>
          </div>
        </div>

        <div className="monitor-meta">
          <span>最近写入：<b>{num(data.lastRowsAffected)}</b> 行</span>
          <span>任务状态：<b>{data.isEnabled ? "已启用" : "已停用"}</b></span>
          <span>数据集标识：<b>{data.key}</b></span>
        </div>

        {data.totalCount === 0 && <div className="empty-state">暂无数据。请到「数据同步」执行该数据集的同步任务。</div>}

        {data.sections && data.sections.length > 0 && <div className="monitor-grid">
          {data.sections.map((section) => <section className="admin-panel monitor-panel" key={section.title}>
            <div className="admin-panel-head"><h2>{section.title}</h2></div>
            <BarList items={section.items} emptyText="暂无数据" />
          </section>)}
        </div>}

        {data.documentation && <section className="admin-panel">
          <div className="admin-panel-head">
            <h2>API 文档</h2>
            <a className="detail-link" href={data.documentation.docUrl} target="_blank" rel="noreferrer">
              Tushare 官方文档（doc_id={data.documentation.docId}）→
            </a>
          </div>
          <div className="monitor-meta">
            <span>接口：<b>{data.documentation.apiName}</b></span>
            <span>落表：<b>{data.documentation.table}</b></span>
            <span>主键：<b>{data.documentation.primaryKey}</b></span>
          </div>
          <p className="monitor-doc-text">{data.documentation.description}</p>
          <div className="monitor-meta">
            <span>权限/限量：<b>{data.documentation.permission}</b></span>
            <span>同步策略：<b>{data.documentation.strategy}</b></span>
          </div>
          <div className="monitor-doc-grid">
            <div>
              <h3 className="monitor-doc-title">输入参数</h3>
              <div className="table-scroll">
                <table className="data-table">
                  <thead><tr><th>名称</th><th>类型</th><th>必填</th><th>说明</th></tr></thead>
                  <tbody>
                    {(data.documentation.inputs ?? []).map((field) => <tr key={field.name}>
                      <td className="monitor-table-name">{field.name}</td>
                      <td>{field.type}</td>
                      <td>{field.required}</td>
                      <td>{field.description}</td>
                    </tr>)}
                  </tbody>
                </table>
              </div>
            </div>
            <div>
              <h3 className="monitor-doc-title">输出字段</h3>
              <div className="table-scroll">
                <table className="data-table">
                  <thead><tr><th>名称</th><th>类型</th><th>说明</th></tr></thead>
                  <tbody>
                    {(data.documentation.outputs ?? []).map((field) => <tr key={field.name}>
                      <td className="monitor-table-name">{field.name}</td>
                      <td>{field.type}</td>
                      <td>{field.description}</td>
                    </tr>)}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </section>}

        <section className="admin-panel">
          <div className="admin-panel-head">
            <h2>最近同步记录</h2>
            <Link className="detail-link" to="/admin/sync">查看全部运行历史 →</Link>
          </div>
          <div className="table-scroll">
            <table className="data-table">
              <thead>
                <tr><th>开始时间</th><th>状态</th><th>尝试</th><th>耗时</th><th>写入行数</th><th>结束时间</th></tr>
              </thead>
              <tbody>
                {(!data.recentRuns || data.recentRuns.length === 0) && <tr><td colSpan={6} className="empty-state">暂无运行记录。</td></tr>}
                {(data.recentRuns ?? []).map((run) => <tr key={run.id} title={run.errorMessage ?? ""}>
                  <td className="order-time-cell">{formatTime(run.startedAtUtc)}</td>
                  <td><span className={STATUS_BADGE[run.status] ?? "sync-badge"}>{statusLabel(run.status)}</span></td>
                  <td>{run.attempt}</td>
                  <td className="order-time-cell">{formatDuration(run.durationMs)}</td>
                  <td>{num(run.rowsAffected)}</td>
                  <td className="order-time-cell">{formatTime(run.finishedAtUtc)}</td>
                </tr>)}
              </tbody>
            </table>
          </div>
        </section>
      </>}
    </>}
  </div>;
}
