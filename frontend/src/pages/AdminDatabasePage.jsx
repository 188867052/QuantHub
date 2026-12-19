import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { apiDownload, apiRequest, saveBlob, toQuery } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { formatCount } from "../lib/format.js";
import { AdminFeedback, AdminPagination, AdminPermissionNotice, AdminSearchForm } from "../components/admin-ui.jsx";
import { useFlashNotice } from "../hooks/use-flash-notice.js";

const TABLE_PATH = "/admin/database/tables";

export default function AdminDatabasePage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canView = isAuthenticated && hasPermission("database.view");

  const [tables, setTables] = useState([]);
  const [selected, setSelected] = useState(null);
  const [tableSearch, setTableSearch] = useState("");
  const [loadingTables, setLoadingTables] = useState(false);
  const [error, setError] = useState("");

  const [columns, setColumns] = useState([]);
  const [rows, setRows] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [sortBy, setSortBy] = useState("");
  const [sortDir, setSortDir] = useState("asc");
  const [busy, setBusy] = useState(false);
  const [exporting, setExporting] = useState(false);
  const [notice, flash] = useFlashNotice();

  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  const filteredTables = useMemo(() => {
    const keyword = tableSearch.trim().toLowerCase();
    return keyword ? tables.filter((table) => table.name.toLowerCase().includes(keyword)) : tables;
  }, [tables, tableSearch]);

  // 加载表清单（一次性，不分页）。
  useEffect(() => {
    if (!canView) return undefined;
    let active = true;
    setLoadingTables(true);
    apiRequest(TABLE_PATH)
      .then((response) => {
        if (!active) return;
        const list = response?.tables ?? [];
        setTables(list);
        setSelected((current) => current ?? list[0]?.name ?? null);
        setError("");
      })
      .catch((requestError) => { if (active) setError(requestError.message); })
      .finally(() => { if (active) setLoadingTables(false); });
    return () => { active = false; };
  }, [canView]);

  // 加载当前表的数据；切换表/搜索/翻页时重置页码并重新请求。
  useEffect(() => {
    if (!canView || !selected) return undefined;
    let active = true;
    setBusy(true);
    const query = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (appliedSearch) query.set("search", appliedSearch);
    if (sortBy) { query.set("sortBy", sortBy); query.set("sortDir", sortDir); }
    apiRequest(`${TABLE_PATH}/${encodeURIComponent(selected)}/rows?${query}`)
      .then((response) => {
        if (!active) return;
        setColumns(response?.columns ?? []);
        setRows(response?.rows ?? []);
        setTotal(response?.total ?? 0);
        if (response?.page && response.page !== page) setPage(response.page);
        setError("");
      })
      .catch((requestError) => { if (active) setError(requestError.message); })
      .finally(() => { if (active) setBusy(false); });
    return () => { active = false; };
  }, [canView, selected, page, pageSize, appliedSearch, sortBy, sortDir]);

  const selectTable = (name) => {
    setSelected(name);
    setPage(1);
    setSearch("");
    setAppliedSearch("");
    setSortBy("");
    setSortDir("asc");
  };

  const toggleSort = (columnName) => {
    if (sortBy === columnName) {
      setSortDir((current) => (current === "asc" ? "desc" : "asc"));
    } else {
      setSortBy(columnName);
      setSortDir("asc");
    }
    setPage(1);
  };

  const submitSearch = (value) => {
    setAppliedSearch((value ?? "").trim());
    setPage(1);
  };

  const changePageSize = (size) => {
    setPageSize(size);
    setPage(1);
  };

  // 导出当前表：沿用当前搜索词与排序列，导出全部匹配行（不受分页限制，超出单次上限时截断并提示）。
  const exportExcel = async () => {
    if (!selected || exporting) return;
    setError("");
    setExporting(true);
    try {
      const query = toQuery({ search: appliedSearch, sortBy, sortDir: sortBy ? sortDir : "" });
      const { blob, fileName, headers } = await apiDownload(
        `${TABLE_PATH}/${encodeURIComponent(selected)}/export${query ? `?${query}` : ""}`
      );
      saveBlob(blob, fileName || `${selected}.xlsx`);
      const exported = Number(headers.get("X-Export-Rows") ?? total);
      const matched = Number(headers.get("X-Export-Total") ?? total);
      const truncated = headers.get("X-Export-Truncated") === "true";
      if (truncated) {
        const limit = Number(headers.get("X-Export-Limit") ?? exported);
        flash(`已导出前 ${formatCount(exported)} 行（共匹配 ${formatCount(matched)} 行，单次上限 ${formatCount(limit)} 行），可用搜索缩小范围后再导出。`);
      } else {
        flash(`已导出 ${formatCount(exported)} 行数据。`);
      }
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setExporting(false);
    }
  };

  return <div className="admin-shell db-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · DATABASE BROWSER</SectionLabel>
      <h1>数据库浏览</h1>
      <p>只读查看数据库各数据表的内容，支持表名搜索、字段搜索、分页与任意列排序。密码、Token 等敏感字段已自动脱敏。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canView} feature="数据库浏览" />

    {canView && <>
      <AdminFeedback error={error} notice={notice} />

      <div className="db-browser-layout">
        <aside className="db-table-list">
          <div className="db-table-list-head">
            <strong>数据表</strong>
            <span className="db-table-count">
              {tableSearch.trim() ? `${filteredTables.length} / ${tables.length}` : `共 ${tables.length}`} 张
            </span>
          </div>
          <div className="db-table-list-filter">
            <input type="search" value={tableSearch} onChange={(event) => setTableSearch(event.target.value)}
              placeholder="搜索表名…" aria-label="搜索表名" />
          </div>
          <div className="db-table-scroll">
            {loadingTables && <div className="db-table-empty">正在加载…</div>}
            {!loadingTables && tables.length === 0 && <div className="db-table-empty">暂无数据表</div>}
            {!loadingTables && tables.length > 0 && filteredTables.length === 0 && <div className="db-table-empty">没有匹配的数据表</div>}
            {filteredTables.map((table) => <button
              key={table.name}
              type="button"
              className={`db-table-item${selected === table.name ? " active" : ""}`}
              onClick={() => selectTable(table.name)}
            >
              <span className="db-table-name">{table.name}</span>
              <span className="db-table-meta">{formatCount(table.rowCount)} 行 · {table.columnCount} 列</span>
            </button>)}
          </div>
        </aside>

        <section className="db-table-panel">
          {selected ? <>
            <div className="db-panel-head">
              <div className="db-panel-title">
                <h2>{selected}</h2>
                <span className="db-panel-badge">{formatCount(total)} 行</span>
              </div>
              <div className="db-panel-tools">
                <AdminSearchForm
                  value={search}
                  onChange={setSearch}
                  onSubmit={submitSearch}
                  placeholder="搜索本表任意字段…"
                  busy={busy}
                />
                <button
                  type="button"
                  className="button button-outline db-export-button"
                  onClick={exportExcel}
                  disabled={busy || exporting || total === 0}
                  title="按当前搜索与排序导出整张表（不受分页限制，单次最多 50,000 行）为 Excel"
                >{exporting ? "导出中…" : "导出 Excel"}</button>
              </div>
            </div>

            <div className="table-scroll db-table-scroll-wrap">
              <table className="data-table db-data-table">
                <thead>
                  <tr>
                    <th className="db-row-index">#</th>
                    {columns.map((column) => {
                      const active = sortBy === column.name;
                      const marker = active ? (sortDir === "asc" ? "↑" : "↓") : "↕";
                      return <th key={column.name} title={`${column.type || column.name} · 点击排序`}>
                        <button type="button" className={`db-sort-button${active ? " active" : ""}`}
                          onClick={() => toggleSort(column.name)} disabled={busy}>
                          <span>{column.name}</span><span className="db-sort-marker">{marker}</span>
                        </button>
                      </th>;
                    })}
                  </tr>
                </thead>
                <tbody>
                  {busy && rows.length === 0 && <tr><td colSpan={columns.length + 1} className="empty-state">正在加载…</td></tr>}
                  {!busy && rows.length === 0 && <tr><td colSpan={columns.length + 1} className="empty-state">暂无数据。</td></tr>}
                  {rows.map((row, index) => <tr key={index}>
                    <td className="db-row-index">{(page - 1) * pageSize + index + 1}</td>
                    {columns.map((column) => {
                      const value = row[column.name];
                      const text = value == null ? "NULL" : String(value);
                      return <td key={column.name} title={text} className={value == null ? "db-cell-null" : ""}>{text}</td>;
                    })}
                  </tr>)}
                </tbody>
              </table>
            </div>

            {total > 0 && <AdminPagination
              info={`第 ${page} / ${totalPages} 页 · 共 ${formatCount(total)} 行`}
              page={page}
              totalPages={totalPages}
              busy={busy}
              onPageChange={setPage}
              pageSize={pageSize}
              onPageSizeChange={changePageSize}
            />}
          </> : <div className="db-panel-placeholder">从左侧选择一张数据表查看内容。</div>}
        </section>
      </div>
    </>}
  </div>;
}
