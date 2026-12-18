import { useEffect, useRef, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const PAGE_SIZE_OPTIONS = [10, 20, 50];
const STATUS_OPTIONS = [["", "全部状态"], ["enabled", "已启用"], ["disabled", "已停用"], ["expired", "已过期"], ["full", "已达上限"], ["invalid", "已失效"]];
const SORT_FIELDS = [
  ["time", "更新时间"], ["created", "创建时间"], ["title", "标题"], ["offer", "商品"],
  ["status", "状态"], ["order", "排序值"], ["visits", "访问人数"], ["expire", "过期时间"], ["check", "检测时间"]
];
const DEFAULT_SORT_DIR = {
  time: "desc", created: "desc", visits: "desc", expire: "desc", check: "desc",
  title: "asc", offer: "asc", status: "desc", order: "asc"
};
const CHECK_LABELS = { valid: "可打开", invalid: "已失效", unknown: "无法确定" };
const MONTH_OPTIONS = Array.from({ length: 12 }, (_, index) => index + 1);
const EMPTY_FORM = {
  title: "", offerId: "", shareUrl: "", extractCode: "", description: "",
  fileSize: "", isEnabled: true, sortOrder: 0, expirePreset: "never", expireAtUtc: "", visitLimit: 0, remark: "",
  coverageStartYear: "", coverageStartMonth: "", coverageEndYear: "", coverageEndMonth: ""
};
const EXPIRY_OPTIONS = [
  ["1d", "1天"],
  ["7d", "7天"],
  ["30d", "30天"],
  ["1y", "1年"],
  ["never", "永久有效"]
];

const formatTime = (value) => {
  if (!value) return "—";
  const raw = typeof value === "string" && !/(Z|[+-]\d{2}:?\d{2})$/i.test(value) ? `${value}Z` : value;
  const date = new Date(raw);
  return Number.isNaN(date.getTime()) ? "—" : date.toLocaleString("zh-CN", { hour12: false });
};
const toLocalInput = (value) => {
  if (!value) return "";
  const date = new Date(value);
  if (Number.isNaN(date.getTime())) return "";
  const pad = (n) => String(n).padStart(2, "0");
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
};
const getExpiryPreset = (expireAtUtc, createdAtUtc) => {
  if (!expireAtUtc) return "never";
  const created = new Date(createdAtUtc);
  const expires = new Date(expireAtUtc);
  if (Number.isNaN(created.getTime()) || Number.isNaN(expires.getTime())) return "custom";
  const toleranceMs = 5 * 60 * 1000;
  for (const [preset, amount] of [["1d", 1], ["7d", 7], ["30d", 30]]) {
    const expected = new Date(created);
    expected.setUTCDate(expected.getUTCDate() + amount);
    if (Math.abs(expires.getTime() - expected.getTime()) <= toleranceMs) return preset;
  }
  const oneYearLater = new Date(created);
  oneYearLater.setUTCFullYear(oneYearLater.getUTCFullYear() + 1);
  return Math.abs(expires.getTime() - oneYearLater.getTime()) <= toleranceMs ? "1y" : "custom";
};
const getExpiryForPreset = (preset) => {
  const date = new Date();
  if (preset === "never" || preset === "custom") return "";
  if (preset === "1y") date.setUTCFullYear(date.getUTCFullYear() + 1);
  else date.setUTCDate(date.getUTCDate() + Number.parseInt(preset, 10));
  return toLocalInput(date.toISOString());
};
const shorten = (value, max = 42) => value.length > max ? `${value.slice(0, max)}…` : value;
// 年必填、月可空：月留空时起始按年初、结束按年末显示。
const formatCoverage = (item) => {
  if (!item.coverageStartYear || !item.coverageEndYear) return "—";
  const part = (year, month) => `${year}${month ? `-${String(month).padStart(2, "0")}` : ""}`;
  return `${part(item.coverageStartYear, item.coverageStartMonth)} ~ ${part(item.coverageEndYear, item.coverageEndMonth)}`;
};

export default function AdminNetdiskPage() {
  const { isAuthenticated, hasPermission, signOut } = useAuth();
  const canManage = isAuthenticated && hasPermission("netdisk.manage");

  const [data, setData] = useState(null);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [offerFilter, setOfferFilter] = useState("");
  const [offerOptions, setOfferOptions] = useState([]);
  const [status, setStatus] = useState("");
  const [sortBy, setSortBy] = useState("time");
  const [sortDir, setSortDir] = useState("desc");
  const [form, setForm] = useState(null);
  const [editingId, setEditingId] = useState(null);
  const [saving, setSaving] = useState(false);
  const [busy, setBusy] = useState(false);
  const [checkingId, setCheckingId] = useState(null);
  const [checkingAll, setCheckingAll] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [importing, setImporting] = useState(false);
  const [importErrors, setImportErrors] = useState([]);
  const [reloadKey, setReloadKey] = useState(0);
  const fileInputRef = useRef(null);

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    const params = new URLSearchParams();
    params.set("page", String(page));
    params.set("pageSize", String(pageSize));
    if (appliedSearch) params.set("search", appliedSearch);
    if (offerFilter) params.set("offerId", offerFilter);
    if (status) params.set("status", status);
    params.set("sortBy", sortBy);
    params.set("sortDir", sortDir);
    setBusy(true);
    apiRequest(`/admin/netdisk-links?${params.toString()}`)
      .then((response) => { if (active) { setData(response); setError(""); } })
      .catch((requestError) => {
        if (!active) return;
        if (requestError.status === 401) signOut();
        else setError(requestError.message);
      })
      .finally(() => { if (active) setBusy(false); });
    return () => { active = false; };
  }, [canManage, page, pageSize, appliedSearch, offerFilter, status, sortBy, sortDir, reloadKey, signOut]);

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    apiRequest("/admin/netdisk-links/offer-options")
      .then((rows) => { if (active) setOfferOptions(rows ?? []); })
      .catch(() => { if (active) setOfferOptions([]); });
    return () => { active = false; };
  }, [canManage]);

  useEffect(() => {
    if (!form) return undefined;
    const onKeyDown = (event) => { if (event.key === "Escape") setForm(null); };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [form]);

  const flash = (message) => { setNotice(message); setTimeout(() => setNotice(""), 4000); };
  const stats = data?.stats ?? { total: 0, enabled: 0, disabled: 0, expired: 0, totalVisits: 0, fullCount: 0, invalidCount: 0, offerCount: 0 };
  const offerStats = data?.offers ?? [];
  const items = data?.items ?? [];
  const total = data?.total ?? 0;
  const totalPages = Math.max(1, Math.ceil(total / pageSize));
  const sortLabel = `${SORT_FIELDS.find(([value]) => value === sortBy)?.[1] ?? "更新时间"}${sortDir === "asc" ? "升序" : "降序"}`;

  const changeSort = (field) => {
    if (field === sortBy) setSortDir((direction) => direction === "asc" ? "desc" : "asc");
    else { setSortBy(field); setSortDir(DEFAULT_SORT_DIR[field] ?? "asc"); }
    setPage(1);
  };

  const sortHeader = (field, label, sortTitle = label) => {
    const active = sortBy === field;
    return <th key={field} className="log-sort-head" aria-sort={active ? (sortDir === "asc" ? "ascending" : "descending") : "none"}>
      <button type="button" className={`log-sort${active ? " log-sort-active" : ""}`}
        onClick={() => changeSort(field)} title={`按${sortTitle}排序`}>
        {label}<span className="log-sort-arrow" aria-hidden="true">{active ? (sortDir === "asc" ? "↑" : "↓") : "↕"}</span>
      </button>
    </th>;
  };

  const openCreate = () => { setEditingId(null); setForm({ ...EMPTY_FORM, offerId: offerFilter }); };
  const openEdit = (item) => {
    setEditingId(item.id);
    setForm({
      title: item.title,
      offerId: item.offerId ?? "",
      shareUrl: item.shareUrl,
      extractCode: item.extractCode ?? "",
      description: item.description ?? "",
      fileSize: item.fileSize ?? "",
      isEnabled: item.isEnabled,
      sortOrder: item.sortOrder,
      expirePreset: getExpiryPreset(item.expireAtUtc, item.createdAtUtc),
      expireAtUtc: toLocalInput(item.expireAtUtc),
      visitLimit: item.visitLimit ?? 0,
      visitCount: item.visitCount ?? 0,
      remark: item.remark ?? "",
      coverageStartYear: item.coverageStartYear ?? "",
      coverageStartMonth: item.coverageStartMonth ?? "",
      coverageEndYear: item.coverageEndYear ?? "",
      coverageEndMonth: item.coverageEndMonth ?? ""
    });
  };

  const submitForm = async (event) => {
    event.preventDefault();
    setError("");
    setSaving(true);
    const payload = {
      title: form.title.trim(),
      offerId: form.offerId,
      shareUrl: form.shareUrl.trim(),
      extractCode: form.extractCode.trim(),
      description: form.description.trim(),
      fileSize: form.fileSize.trim(),
      isEnabled: form.isEnabled,
      sortOrder: Number(form.sortOrder) || 0,
      expireAtUtc: form.expireAtUtc ? new Date(form.expireAtUtc).toISOString() : "",
      visitLimit: Number(form.visitLimit) || 0,
      remark: form.remark.trim(),
      coverageStartYear: form.coverageStartYear === "" ? null : Number(form.coverageStartYear),
      coverageStartMonth: form.coverageStartMonth === "" ? null : Number(form.coverageStartMonth),
      coverageEndYear: form.coverageEndYear === "" ? null : Number(form.coverageEndYear),
      coverageEndMonth: form.coverageEndMonth === "" ? null : Number(form.coverageEndMonth)
    };
    try {
      await apiRequest(editingId ? `/admin/netdisk-links/${editingId}` : "/admin/netdisk-links", {
        method: editingId ? "PUT" : "POST",
        body: JSON.stringify(payload)
      });
      flash(editingId ? "链接已更新。" : "链接已新增。");
      setForm(null);
      setReloadKey((key) => key + 1);
    } catch (requestError) { setError(requestError.message); }
    finally { setSaving(false); }
  };

  const removeItem = async (item) => {
    if (!window.confirm(`确定删除链接「${item.title}」吗？此操作不可恢复。`)) return;
    setError("");
    try {
      await apiRequest(`/admin/netdisk-links/${item.id}`, { method: "DELETE" });
      flash("链接已删除。");
      setReloadKey((key) => key + 1);
    } catch (requestError) { setError(requestError.message); }
  };

  const toggleItem = async (item) => {
    setError("");
    try {
      await apiRequest(`/admin/netdisk-links/${item.id}/toggle`, {
        method: "POST", body: JSON.stringify({ isEnabled: !item.isEnabled })
      });
      flash(item.isEnabled ? "链接已停用。" : "链接已启用。");
      setReloadKey((key) => key + 1);
    } catch (requestError) { setError(requestError.message); }
  };

  const copyText = async (text) => {
    try {
      if (navigator.clipboard?.writeText) { await navigator.clipboard.writeText(text); return true; }
      const area = document.createElement("textarea");
      area.value = text;
      area.style.position = "fixed";
      area.style.opacity = "0";
      document.body.appendChild(area);
      area.select();
      const ok = document.execCommand("copy");
      area.remove();
      return ok;
    } catch { return false; }
  };

  const copyItem = async (item) => {
    setError("");
    try {
      const result = await apiRequest(`/admin/netdisk-links/${item.id}/copy`, { method: "POST" });
      const ok = await copyText(result.text);
      flash(ok ? `已复制「${item.title}」的链接与提取码。` : `复制失败，请手动复制：${result.shareLink}${result.extractCode ? ` 提取码 ${result.extractCode}` : ""}`);
      setReloadKey((key) => key + 1);
    } catch (requestError) { setError(requestError.message); }
  };

  const openItem = async (item, event) => {
    event?.preventDefault();
    setError("");
    try {
      const result = await apiRequest(`/admin/netdisk-links/${item.id}/visit`, { method: "POST" });
      window.open(result.shareLink, "_blank", "noopener,noreferrer");
      setReloadKey((key) => key + 1);
    } catch (requestError) { setError(requestError.message); }
  };

  const checkItem = async (item) => {
    setError("");
    setCheckingId(item.id);
    try {
      const result = await apiRequest(`/admin/netdisk-links/${item.id}/check`, { method: "POST" });
      flash(`${item.title}：${result.checkStatus === "invalid" ? "❌ " : result.checkStatus === "valid" ? "✅ " : "⚠️ "}${result.checkMessage}`);
      setReloadKey((key) => key + 1);
    } catch (requestError) { setError(requestError.message); }
    finally { setCheckingId(null); }
  };

  const checkAll = async () => {
    if (checkingAll || checkingId !== null) return;
    setError("");
    setCheckingAll(true);
    try {
      const result = await apiRequest("/admin/netdisk-links/check-all", { method: "POST" });
      setReloadKey((key) => key + 1);
      flash(`一键检测完成：共 ${result.total} 个 · 可打开 ${result.valid} · 已失效 ${result.invalid} · 无法确定 ${result.unknown}${result.disabled > 0 ? ` · 已自动停用 ${result.disabled} 个失效链接` : ""}`);
    } catch (requestError) { setError(requestError.message); }
    finally { setCheckingAll(false); }
  };

  const exportCsv = async () => {
    setError(""); setImportErrors([]);
    try {
      const result = await apiRequest("/admin/netdisk-links/export");
      // 加 BOM，Excel 打开中文不乱码
      const blob = new Blob(["\uFEFF" + result.csv], { type: "text/csv;charset=utf-8" });
      const url = URL.createObjectURL(blob);
      const anchor = document.createElement("a");
      anchor.href = url;
      anchor.download = result.fileName || "网盘链接.csv";
      document.body.appendChild(anchor);
      anchor.click();
      anchor.remove();
      URL.revokeObjectURL(url);
      flash("已导出全部链接，可用 Excel 编辑后再导入。");
    } catch (requestError) { setError(requestError.message); }
  };

  const onImportFile = async (event) => {
    const file = event.target.files?.[0];
    event.target.value = "";
    if (!file) return;
    setError(""); setNotice(""); setImportErrors([]);
    setImporting(true);
    try {
      const csv = await file.text();
      const result = await apiRequest("/admin/netdisk-links/import", { method: "POST", body: JSON.stringify({ csv }) });
      setImportErrors(result.errors ?? []);
      flash(`导入完成：新增 ${result.created} 条 · 更新 ${result.updated} 条 · 未通过 ${result.failed} 条`);
      setReloadKey((key) => key + 1);
    } catch (requestError) { setError(requestError.message); }
    finally { setImporting(false); }
  };

  const checkBadge = (item) => {
    const status = item.checkStatus ?? "unknown";
    const label = item.checkStatus ? (CHECK_LABELS[status] ?? status) : "未检测";
    const cls = item.checkStatus ? `netdisk-badge-${status}` : "netdisk-badge-unchecked";
    return <span className={`netdisk-badge ${cls}`} title={item.checkMessage || "尚未检测该链接是否可以打开"}>{label}</span>;
  };

  const statusBadge = (item) => item.isInvalid
    ? <span className="netdisk-badge netdisk-badge-invalid">已失效</span>
    : item.isFull
    ? <span className="netdisk-badge netdisk-badge-full">已达上限</span>
    : item.isExpired
      ? <span className="netdisk-badge netdisk-badge-expired">已过期</span>
      : item.isEnabled
        ? <span className="netdisk-badge netdisk-badge-enabled">已启用</span>
        : <span className="netdisk-badge netdisk-badge-disabled">已停用</span>;

  const rowActions = (item) => <>
    <button type="button" className="detail-link" onClick={() => checkItem(item)} disabled={checkingId !== null || checkingAll}>
      {checkingId === item.id ? "检测中…" : "检测"}
    </button>
    <button type="button" className="detail-link" onClick={() => copyItem(item)}>复制链接</button>
    <button type="button" className="detail-link" onClick={() => openEdit(item)}>编辑</button>
    <button type="button" className="detail-link" onClick={() => toggleItem(item)}>{item.isEnabled ? "停用" : "启用"}</button>
    <button type="button" className="detail-link" onClick={() => removeItem(item)}>删除</button>
  </>;

  return <div className="admin-shell sync-admin-shell netdisk-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · NETDISK LINKS</SectionLabel>
      <h1>网盘链接管理</h1>
      <p>维护商品对应的网盘分享链接与提取码：一个商品可以挂多条链接，每条链接都要标注数据时间范围（年份必填、月份可留空）；支持按商品筛选，并按过期时间、访问人数上限和上下架状态管理，可手动检测链接是否可以打开并标记是否已失效。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问网盘链接管理。</div>}
    {isAuthenticated && !canManage && <div className="admin-message">当前账户没有网盘链接管理权限。如需开通，请联系管理员。</div>}

    {canManage && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}
      {notice && <div className="success-message admin-feedback">{notice}</div>}
      {importErrors.length > 0 && <div className="inline-error admin-feedback">
        导入有 {importErrors.length} 行未通过：{importErrors.slice(0, 5).map((entry) => `第 ${entry.row} 行 ${entry.message}`).join("；")}{importErrors.length > 5 ? " …" : ""}
      </div>}

      <div className="orders-admin-stats">
        <div className="stat-card"><span>链接总数</span><strong>{stats.total}</strong></div>
        <div className="stat-card"><span>已启用 · 涉及商品</span><strong>{stats.enabled} · {stats.offerCount}</strong></div>
        <div className="stat-card"><span>已停用 / 已过期 / 已失效</span><strong>{stats.disabled} / {stats.expired} / {stats.invalidCount}</strong></div>
        <div className="stat-card"><span>累计访问人数 · 已达上限</span><strong>{stats.totalVisits} · {stats.fullCount}</strong></div>
      </div>

      <div className="admin-panel">
        <div className="admin-panel-head">
          <h2>链接列表</h2>
          <div className="variable-toolbar">
            <button type="button" className="button button-outline" onClick={() => setReloadKey((key) => key + 1)} disabled={busy || checkingAll}>刷新</button>
            <button type="button" className="button button-outline" onClick={checkAll} disabled={busy || checkingAll || checkingId !== null} title="检测全部链接是否可打开，并自动停用检测为失效的链接">
              {checkingAll ? "检测中…" : "一键检测"}
            </button>
            <button type="button" className="button button-outline" onClick={exportCsv} disabled={busy || checkingAll} title="导出全部链接为 CSV，可用 Excel 编辑后再导入">
              导出 Excel
            </button>
            <button type="button" className="button button-outline" onClick={() => fileInputRef.current?.click()} disabled={importing || checkingAll} title="导入编辑后的 CSV：链接ID 留空为新增，填写已有 ID 为更新">
              {importing ? "导入中…" : "导入 Excel"}
            </button>
            <input ref={fileInputRef} type="file" accept=".csv,text/csv" style={{ display: "none" }} onChange={onImportFile} />
            <button type="button" className="button button-lime" onClick={openCreate} disabled={checkingAll}>新增链接</button>
          </div>
        </div>

        <div className="orders-admin-toolbar">
          <form className="orders-admin-search" onSubmit={(event) => { event.preventDefault(); setAppliedSearch(search.trim()); setPage(1); }}>
            <input type="search" value={search} onChange={(event) => setSearch(event.target.value)} placeholder="搜索标题、商品、链接、描述…" />
            <button type="submit" className="button button-outline" disabled={busy}>搜索</button>
          </form>
          <div className="logs-admin-filters">
            <label className="logs-filter">商品
              <select value={offerFilter} onChange={(event) => { setOfferFilter(event.target.value); setPage(1); }}>
                <option value="">全部商品</option>
                {offerStats.map((entry) => <option key={entry.offerId ?? "none"} value={entry.offerId ?? ""}>{entry.offerName} ({entry.count})</option>)}
              </select>
            </label>
            <label className="logs-filter">状态
              <select value={status} onChange={(event) => { setStatus(event.target.value); setPage(1); }}>
                {STATUS_OPTIONS.map(([value, label]) => <option key={value} value={value}>{label}</option>)}
              </select>
            </label>
            <label className="logs-filter">排序
              <select value={sortBy} onChange={(event) => changeSort(event.target.value)}>
                {SORT_FIELDS.map(([value, label]) => <option key={value} value={value}>{label}</option>)}
              </select>
            </label>
            <label className="logs-filter">每页
              <select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }}>
                {PAGE_SIZE_OPTIONS.map((value) => <option key={value} value={value}>{value} 条</option>)}
              </select>
            </label>
            <button type="button" className="button button-outline" onClick={() => setSortDir((direction) => direction === "asc" ? "desc" : "asc")}>
              {sortDir === "asc" ? "升序 ↑" : "降序 ↓"}
            </button>
          </div>
        </div>

        <div className="table-scroll netdisk-admin-table">
          <table className="data-table">
            <thead>
              <tr>
                {sortHeader("title", "标题")}
                {sortHeader("offer", "商品")}
                <th>分享链接 / 提取码</th>
                {sortHeader("status", "状态")}
                {sortHeader("check", "检测结果", "检测时间")}
                <th>数据期间</th>
                {sortHeader("expire", "过期时间")}
                {sortHeader("visits", "访问人数")}
                {sortHeader("time", "更新时间")}
                <th>操作</th>
              </tr>
            </thead>
            <tbody>
              {busy && items.length === 0 && <tr><td colSpan={10} className="empty-state">正在加载…</td></tr>}
              {!busy && items.length === 0 && <tr><td colSpan={10} className="empty-state">暂无链接，点击「新增链接」开始添加。</td></tr>}
              {items.map((item) => <tr key={item.id}>
                <td className="netdisk-title-cell" title={`${item.title}${item.description ? `\n${item.description}` : ""}`}>
                  <strong>{item.title}</strong>
                  {item.description && <small>{shorten(item.description, 46)}</small>}
                </td>
                <td className="netdisk-offer-cell" title={item.offerId ?? ""}>
                  <span className="releases-type-badge">{item.offerName ?? "未关联商品"}</span>
                  {item.offerId && <small>{item.offerId}</small>}
                </td>
                <td className="netdisk-link-cell">
                  <a href={item.shareLink} target="_blank" rel="noreferrer" title={item.shareLink}
                    onClick={(event) => openItem(item, event)}>{shorten(item.shareUrl, 40)}</a>
                  {item.extractCode && <code className="netdisk-code" title="提取码">提取码 {item.extractCode}</code>}
                </td>
                <td className="netdisk-status-cell">{statusBadge(item)}</td>
                <td className="netdisk-check-cell">
                  {checkBadge(item)}
                  {item.lastCheckedAtUtc && <small title={item.checkMessage || ""}>{formatTime(item.lastCheckedAtUtc)}</small>}
                </td>
                <td className="netdisk-coverage-cell">{formatCoverage(item)}</td>
                <td className="order-time-cell">{item.expireAtUtc ? formatTime(item.expireAtUtc) : <span className="netdisk-forever">永久有效</span>}</td>
                <td className="netdisk-visits-cell">{item.visitCount} / {item.visitLimit || "不限"}</td>
                <td className="order-time-cell">{formatTime(item.updatedAtUtc)}</td>
                <td className="netdisk-actions-cell">{rowActions(item)}</td>
              </tr>)}
            </tbody>
          </table>
        </div>

        <div className="netdisk-admin-cards">
          {!busy && items.length === 0 && <div className="admin-message">暂无链接，点击「新增链接」开始添加。</div>}
          {items.map((item) => <article className="log-card" key={item.id}>
            <div className="log-card-top"><strong>{item.title}</strong>{statusBadge(item)}</div>
            <p className="netdisk-card-link"><a href={item.shareLink} target="_blank" rel="noreferrer"
              onClick={(event) => openItem(item, event)}>{shorten(item.shareLink, 58)}</a></p>
            <p className="log-card-meta">{item.offerName ?? "未关联商品"} · 数据期间 {formatCoverage(item)}</p>
            <p className="log-card-meta">提取码 {item.extractCode || "无"} · 访问 {item.visitCount}/{item.visitLimit || "不限"} · 过期 {item.expireAtUtc ? formatTime(item.expireAtUtc) : "永久有效"}</p>
            <p className="log-card-meta">检测结果 {checkBadge(item)}{item.checkMessage ? ` · ${item.checkMessage}` : ""}{item.lastCheckedAtUtc ? ` · ${formatTime(item.lastCheckedAtUtc)}` : ""}</p>
            <div className="netdisk-card-actions">{rowActions(item)}</div>
          </article>)}
        </div>

        <div className="admin-pagination">
          <span className="admin-pagination-info">第 {page} / {totalPages} 页 · 共 {total} 条链接 · 按{sortLabel}</span>
          <div className="admin-pagination-controls">
            <button type="button" className="button button-outline" onClick={() => setPage((value) => Math.max(1, value - 1))} disabled={page <= 1 || busy}>上一页</button>
            <button type="button" className="button button-outline" onClick={() => setPage((value) => Math.min(totalPages, value + 1))} disabled={page >= totalPages || busy}>下一页</button>
          </div>
        </div>
      </div>
    </>}

    {form && <div className="modal-backdrop" onClick={() => setForm(null)}>
      <div className="offer-modal netdisk-modal" onClick={(event) => event.stopPropagation()}>
        <div className="offer-modal-head">
          <strong>{editingId ? `编辑链接 · #${editingId}` : "新增网盘链接"}</strong>
          <button type="button" className="modal-close" onClick={() => setForm(null)} aria-label="关闭">×</button>
        </div>
        <div className="offer-modal-body">
          <form className="variable-form netdisk-form" onSubmit={submitForm}>
            <label>标题 *
              <input value={form.title} required maxLength={200} placeholder="例如：2026 年 A 股日线数据包"
                onChange={(event) => setForm({ ...form, title: event.target.value })} />
            </label>
            <label className="netdisk-form-wide">商品 *
              <select value={form.offerId} required onChange={(event) => setForm({ ...form, offerId: event.target.value })}>
                <option value="">请选择该链接对应的商品</option>
                {form.offerId && !offerOptions.some((option) => option.id === form.offerId) && <option value={form.offerId}>{form.offerId}（商品已删除）</option>}
                <optgroup label="套餐">
                  {offerOptions.filter((option) => option.kind === "Package").map((option) => <option key={option.id} value={option.id}>{option.name}（{option.id}）</option>)}
                </optgroup>
                <optgroup label="单项数据">
                  {offerOptions.filter((option) => option.kind !== "Package").map((option) => <option key={option.id} value={option.id}>{option.name}（{option.id}）</option>)}
                </optgroup>
              </select>
              <small className="netdisk-form-hint">一个商品可以挂多条链接，前台按商品展示该商品的全部网盘链接。</small>
            </label>
            <label>数据起始 *
              <div className="netdisk-range">
                <input type="number" min="1980" max="2100" required placeholder="年" value={form.coverageStartYear}
                  onChange={(event) => setForm({ ...form, coverageStartYear: event.target.value })} />
                <select value={form.coverageStartMonth} onChange={(event) => setForm({ ...form, coverageStartMonth: event.target.value })}>
                  <option value="">月（可选）</option>
                  {MONTH_OPTIONS.map((month) => <option key={month} value={month}>{month} 月</option>)}
                </select>
              </div>
              <small className="netdisk-form-hint">年份必填，月份留空表示该年年初。</small>
            </label>
            <label>数据结束 *
              <div className="netdisk-range">
                <input type="number" min="1980" max="2100" required placeholder="年" value={form.coverageEndYear}
                  onChange={(event) => setForm({ ...form, coverageEndYear: event.target.value })} />
                <select value={form.coverageEndMonth} onChange={(event) => setForm({ ...form, coverageEndMonth: event.target.value })}>
                  <option value="">月（可选）</option>
                  {MONTH_OPTIONS.map((month) => <option key={month} value={month}>{month} 月</option>)}
                </select>
              </div>
              <small className="netdisk-form-hint">年份必填，月份留空表示该年年末。</small>
            </label>
            <label className="netdisk-form-wide">分享链接 *
              <input value={form.shareUrl} required maxLength={1000} placeholder="https://pan.baidu.com/s/1abcdefg"
                onChange={(event) => setForm({ ...form, shareUrl: event.target.value })} />
            </label>
            <label>提取码
              <input value={form.extractCode} maxLength={16} placeholder="链接含 pwd 参数时会自动识别"
                onChange={(event) => setForm({ ...form, extractCode: event.target.value })} />
            </label>
            <label>文件大小
              <input value={form.fileSize} maxLength={64} placeholder="例如 2.4 GB"
                onChange={(event) => setForm({ ...form, fileSize: event.target.value })} />
            </label>
            <label>有效期
              <select value={form.expirePreset} onChange={(event) => {
                const expirePreset = event.target.value;
                setForm({
                  ...form,
                  expirePreset,
                  expireAtUtc: expirePreset === "custom" ? form.expireAtUtc : getExpiryForPreset(expirePreset)
                });
              }}>
                {EXPIRY_OPTIONS.map(([value, label]) => <option key={value} value={value}>{label}</option>)}
                {form.expirePreset === "custom" && <option value="custom">自定义</option>}
              </select>
              <small className="netdisk-form-hint">选择后自动计算到期时间；永久有效不设置到期时间。</small>
            </label>
            <label>过期时间
              <input type={form.expirePreset === "never" ? "text" : "datetime-local"}
                value={form.expirePreset === "never" ? "永久有效" : form.expireAtUtc}
                disabled={form.expirePreset === "never"}
                onChange={(event) => setForm({
                  ...form,
                  expirePreset: event.target.value ? "custom" : "never",
                  expireAtUtc: event.target.value
                })} />
              <small className="netdisk-form-hint">到期后链接不可访问；可手动调整具体时间。</small>
            </label>
            <label>访问人数上限
              <input type="number" min="0" max="1000000" value={form.visitLimit}
                onChange={(event) => setForm({ ...form, visitLimit: event.target.value })} />
              <small className="netdisk-form-hint">0 或留空表示不限制；{editingId ? `当前已访问 ${form.visitCount ?? 0} 人。` : "打开链接时计入访问人数。"}</small>
            </label>
            <label>排序值
              <input type="number" value={form.sortOrder}
                onChange={(event) => setForm({ ...form, sortOrder: event.target.value })} />
            </label>
            <label className="netdisk-form-wide">描述
              <input value={form.description} maxLength={1000} placeholder="链接内容说明（可选）"
                onChange={(event) => setForm({ ...form, description: event.target.value })} />
            </label>
            <label className="netdisk-form-wide">备注
              <input value={form.remark} maxLength={1000} placeholder="内部备注（可选）"
                onChange={(event) => setForm({ ...form, remark: event.target.value })} />
            </label>
            <label className="variable-check netdisk-form-wide">
              <input type="checkbox" checked={form.isEnabled} onChange={(event) => setForm({ ...form, isEnabled: event.target.checked })} />
              启用该链接（停用后仍可在后台查看与编辑）
            </label>
            <div className="variable-form-actions netdisk-form-wide">
              <button type="button" className="button button-outline" onClick={() => setForm(null)}>取消</button>
              <button type="submit" className="button button-lime" disabled={saving}>{saving ? "保存中…" : "保存"}</button>
            </div>
          </form>
        </div>
      </div>
    </div>}
  </div>;
}
