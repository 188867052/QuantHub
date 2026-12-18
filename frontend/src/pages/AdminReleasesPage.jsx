import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { PAGE_SIZE_OPTIONS, formatTime } from "../lib/format.js";
import { AdminFeedback, AdminModal, AdminPagination, AdminPermissionNotice, AdminSearchForm, StatCards } from "../components/admin-ui.jsx";
import { useAdminList } from "../hooks/use-admin-list.js";

const TYPE_OPTIONS = [["", "全部类型"], ["Init", "表定义"], ["Seed", "数据种子"], ["Once", "一次性脚本"], ["Legacy", "历史导入"]];
const STATUS_OPTIONS = [["", "全部状态"], ["Applied", "成功"], ["Failed", "失败"], ["Legacy", "历史"]];
const SORT_FIELDS = [["time", "执行时间"], ["duration", "耗时"], ["status", "状态"], ["name", "脚本名"], ["type", "类型"], ["batch", "批次"]];
const SORT_DIRECTIONS = [["desc", "降序 ↓"], ["asc", "升序 ↑"]];
const DEFAULT_SORT_DIR = { time: "desc", duration: "desc", status: "asc", name: "asc", type: "asc", batch: "asc" };
const SORT_COLUMNS = [["time", "时间"], ["batch", "批次"], ["type", "类型"], ["name", "脚本"], ["status", "状态"], ["duration", "耗时"]];

const formatDuration = (value) => `${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 1 })} ms`;
const typeLabel = (value) => TYPE_OPTIONS.find(([key]) => key === value)?.[1] ?? value;
const statusClass = (status) => status === "Failed"
  ? "log-status log-status-error"
  : status === "Applied" ? "log-status log-status-ok" : "log-status log-status-warn";

export default function AdminReleasesPage() {
  const { isAuthenticated, hasPermission, signOut } = useAuth();
  const canView = isAuthenticated && hasPermission("releases.view");
  const [batchId, setBatchId] = useState("");
  const [scriptType, setScriptType] = useState("");
  const [status, setStatus] = useState("");
  const [sortBy, setSortBy] = useState("time");
  const [sortDir, setSortDir] = useState("desc");
  const [detail, setDetail] = useState(null);
  const list = useAdminList({
    path: "/admin/releases",
    enabled: canView,
    filters: { batchId, scriptType, status, sortBy, sortDir },
    onUnauthorized: signOut
  });
  const { items, total, page, pageSize, totalPages, search, setSearch, submitSearch, setPage, setPageSize, busy, error, setError, reload } = list;

  useEffect(() => {
    if (!detail) return undefined;
    const onKeyDown = (event) => { if (event.key === "Escape") setDetail(null); };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [detail]);

  const stats = list.data?.stats ?? { totalRuns: 0, appliedRuns: 0, failedRuns: 0, batchCount: 0, averageDurationMs: 0, totalDurationMs: 0, lastAppliedAt: null, typeCounts: [] };
  const batches = list.data?.batches ?? [];
  const sortLabel = `${SORT_FIELDS.find(([value]) => value === sortBy)?.[1] ?? "执行时间"}${sortDir === "asc" ? "升序" : "降序"}`;

  const resetFilters = () => {
    setBatchId(""); setScriptType(""); setStatus(""); setSearch(""); submitSearch("");
    setPage(1);
  };

  const changeSort = (field) => {
    if (field === sortBy) setSortDir((direction) => direction === "asc" ? "desc" : "asc");
    else { setSortBy(field); setSortDir(DEFAULT_SORT_DIR[field] ?? "asc"); }
    setPage(1);
  };

  const sortHeader = (field, label) => {
    const active = sortBy === field;
    return <th key={field} className="log-sort-head" aria-sort={active ? (sortDir === "asc" ? "ascending" : "descending") : "none"}>
      <button
        type="button"
        className={`log-sort${active ? " log-sort-active" : ""}`}
        onClick={() => changeSort(field)}
        title={`按${label}排序`}
      >
        {label}<span className="log-sort-arrow" aria-hidden="true">{active ? (sortDir === "asc" ? "↑" : "↓") : "↕"}</span>
      </button>
    </th>;
  };

  const openDetail = async (id) => {
    try {
      setDetail(await apiRequest(`/admin/releases/${id}`));
    } catch (requestError) {
      setError(requestError.message);
    }
  };

  return <div className="admin-shell releases-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · RELEASES</SectionLabel>
      <h1>Release SQL 执行记录</h1>
      <p>每次发布或重启执行的 SQL 脚本都会记录在 __MigrationLogs，可按批次查看执行结果、耗时与校验和。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canView} feature="Release 执行记录" />

    {canView && <>
      <AdminFeedback error={error} />

      <StatCards items={[
        { label: "执行总次数", value: stats.totalRuns.toLocaleString("zh-CN") },
        { label: "Release 批次", value: stats.batchCount.toLocaleString("zh-CN") },
        { label: "失败脚本", value: stats.failedRuns.toLocaleString("zh-CN") },
        { label: "平均耗时", value: formatDuration(stats.averageDurationMs) }
      ]} />

      <div className="releases-batches">
        <div className="releases-batches-head">
          <strong>Release 批次</strong>
          <span>最近 {batches.length} 个批次{batchId ? ` · 已选 ${batchId}` : ""}</span>
          {batchId && <button type="button" className="button button-outline" onClick={() => { setBatchId(""); setPage(1); }}>全部批次</button>}
        </div>
        <div className="releases-batch-list">
          {batches.map((batch) => <button
            type="button"
            key={batch.batchId || "legacy"}
            className={`releases-batch${batchId === batch.batchId ? " is-active" : ""}`}
            onClick={() => { setBatchId(batch.batchId); setPage(1); }}
          >
            <code>{batch.batchId || "(旧版导入)"}</code>
            <span className="releases-batch-time">{formatTime(batch.lastAppliedAt)}</span>
            <span className="releases-batch-meta">{batch.runCount} 个脚本 · {batch.failedCount > 0 ? `${batch.failedCount} 失败` : "全部成功"} · {formatDuration(batch.totalDurationMs)}</span>
            <span className="releases-batch-types">{batch.types.map((type) => <em key={type}>{type}</em>)}</span>
          </button>)}
          {batches.length === 0 && <div className="empty-state">暂无执行批次。</div>}
        </div>
      </div>

      <div className="logs-admin-toolbar">
        <AdminSearchForm value={search} onChange={setSearch} onSubmit={submitSearch}
          placeholder="搜索脚本名、批次或错误信息…" inputLabel="搜索 SQL 执行记录" busy={busy} />
        <div className="logs-admin-filters">
          <label className="logs-filter">类型
            <select className="releases-type" value={scriptType} onChange={(event) => { setScriptType(event.target.value); setPage(1); }} aria-label="脚本类型">
              {TYPE_OPTIONS.map(([value, label]) => <option value={value} key={value || "all-type"}>{label}</option>)}
            </select>
          </label>
          <label className="logs-filter">状态
            <select className="releases-status" value={status} onChange={(event) => { setStatus(event.target.value); setPage(1); }} aria-label="执行状态">
              {STATUS_OPTIONS.map(([value, label]) => <option value={value} key={value || "all-status"}>{label}</option>)}
            </select>
          </label>
          <label className="logs-filter">排序
            <select className="logs-sort-field" value={sortBy} onChange={(event) => { setSortBy(event.target.value); setSortDir(DEFAULT_SORT_DIR[event.target.value] ?? "asc"); setPage(1); }} aria-label="排序字段">
              {SORT_FIELDS.map(([value, label]) => <option value={value} key={value}>{label}</option>)}
            </select>
          </label>
          <label className="logs-filter">顺序
            <select className="logs-sort-dir" value={sortDir} onChange={(event) => { setSortDir(event.target.value); setPage(1); }} aria-label="排序方向">
              {SORT_DIRECTIONS.map(([value, label]) => <option value={value} key={value}>{label}</option>)}
            </select>
          </label>
          <button type="button" className="button button-outline" onClick={resetFilters}>重置</button>
          <button type="button" className="button button-outline" disabled={busy} onClick={reload}>刷新</button>
        </div>
      </div>

      <div className="logs-admin-actions">
        <label className="admin-page-size">每页
          <select value={pageSize} onChange={(event) => setPageSize(Number(event.target.value))}>
            {PAGE_SIZE_OPTIONS.map((size) => <option value={size} key={size}>{size}</option>)}
          </select>
        </label>
        <span className="releases-last">最近执行：{formatTime(stats.lastAppliedAt)} · 累计耗时 {formatDuration(stats.totalDurationMs)}</span>
      </div>

      {busy && <div className="admin-loading">正在加载执行记录…</div>}
      {!busy && items.length === 0 && !error && <div className="empty-state">没有符合条件的 SQL 执行记录。</div>}

      {items.length > 0 && <>
        <div className="table-scroll logs-admin-table">
          <table className="data-table">
            <thead>
              <tr>
                {SORT_COLUMNS.map(([field, label]) => sortHeader(field, label))}
                <th>操作</th>
              </tr>
            </thead>
            <tbody>
              {items.map((row) => <tr key={row.id}>
                <td className="order-time-cell">{formatTime(row.appliedAt)}</td>
                <td><code className="releases-batch-code" title={row.batchId}>{row.batchId || "—"}</code></td>
                <td><span className="releases-type-badge">{typeLabel(row.scriptType)}</span></td>
                <td className="logs-path-cell" title={row.name}>{row.name}</td>
                <td><span className={statusClass(row.status)}>{row.status}</span></td>
                <td className="order-time-cell">{formatDuration(row.durationMs)}</td>
                <td><button type="button" className="detail-link" onClick={() => openDetail(row.id)}>详情</button></td>
              </tr>)}
            </tbody>
          </table>
        </div>

        <div className="logs-admin-cards">
          {items.map((row) => <article className="log-card" key={row.id}>
            <div className="log-card-top">
              <span className="releases-type-badge">{typeLabel(row.scriptType)}</span>
              <span className={statusClass(row.status)}>{row.status}</span>
              <button type="button" className="detail-link" onClick={() => openDetail(row.id)}>详情</button>
            </div>
            <p className="logs-path-cell">{row.name}</p>
            <div className="log-card-foot">
              <span>{formatTime(row.appliedAt)}</span>
              <span>{formatDuration(row.durationMs)}</span>
            </div>
            <p className="log-card-meta">批次 {row.batchId || "旧版导入"}</p>
          </article>)}
        </div>

        <AdminPagination info={`第 ${page} / ${totalPages} 页 · 共 ${total} 条记录 · 按${sortLabel}`}
          page={page} totalPages={totalPages} busy={busy} onPageChange={setPage} />
      </>}
    </>}

    {detail && <AdminModal className="log-detail-modal" title={`执行记录 #${detail.id}`} onClose={() => setDetail(null)}>
      <ul className="log-detail-list">
        {[
          ["执行时间", formatTime(detail.appliedAt)],
          ["Release 批次", detail.batchId || "—"],
          ["脚本类型", typeLabel(detail.scriptType)],
          ["脚本文件", detail.name],
          ["状态", detail.status],
          ["耗时", formatDuration(detail.durationMs)],
          ["SHA-256 校验和", detail.checksum || "—"],
          ["错误信息", detail.message || "—"]
        ].map(([label, value]) => <li key={label}><span>{label}</span><em>{value}</em></li>)}
      </ul>
    </AdminModal>}
  </div>;
}
