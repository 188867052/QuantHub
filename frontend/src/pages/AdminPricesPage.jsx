import { useCallback, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const money = (value) => `¥${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 2 })}`;
const formatTime = (value) => {
  if (!value) return "—";
  const raw = typeof value === "string" && !/(Z|[+-]\d{2}:?\d{2})$/i.test(value) ? `${value}Z` : value;
  const date = new Date(raw);
  return Number.isNaN(date.getTime()) ? "—" : date.toLocaleString("zh-CN", { hour12: false });
};
const effective = (row) => row.configPrice ?? row.defaultPrice;
const effectiveOriginal = (row) => row.configOriginalPrice ?? row.defaultOriginalPrice;

export default function AdminPricesPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("prices.manage");

  const [rows, setRows] = useState([]);
  const [query, setQuery] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [form, setForm] = useState(null);
  const [savingId, setSavingId] = useState("");
  const [togglingId, setTogglingId] = useState("");

  const load = useCallback(() => {
    setBusy(true);
    apiRequest("/admin/prices")
      .then((data) => { setRows(data ?? []); setError(""); })
      .catch((e) => setError(e.message))
      .finally(() => setBusy(false));
  }, []);

  useEffect(() => {
    if (!canManage) return;
    load();
  }, [canManage, load]);

  const filtered = rows.filter((row) => {
    const q = query.trim().toLowerCase();
    return !q || `${row.name} ${row.id} ${row.category} ${row.kind}`.toLowerCase().includes(q);
  });
  const packages = filtered.filter((x) => x.kind === "Package");
  const items = filtered.filter((x) => x.kind === "Item");

  const openEdit = (row) => {
    setNotice("");
    setForm({
      id: row.id,
      name: row.name,
      price: String(effective(row)),
      originalPrice: effectiveOriginal(row) == null ? "" : String(effectiveOriginal(row))
    });
  };

  const save = async (event) => {
    event.preventDefault();
    if (!form) return;
    const price = form.price.trim() === "" ? null : Number(form.price);
    const originalPrice = form.originalPrice.trim() === "" ? null : Number(form.originalPrice);
    if (price !== null && (!Number.isFinite(price) || price < 0)) { setError("价格必须是非负数字。"); return; }
    if (originalPrice !== null && (!Number.isFinite(originalPrice) || originalPrice < 0)) { setError("原价必须是非负数字。"); return; }
    setSavingId(form.id);
    setError("");
    try {
      const updated = await apiRequest(`/admin/prices/${encodeURIComponent(form.id)}`, {
        method: "PUT",
        body: JSON.stringify({ price, originalPrice, isActive: rows.find((r) => r.id === form.id)?.isActive ?? true })
      });
      setRows((current) => current.map((r) => r.id === form.id ? updated : r));
      setForm(null);
      setNotice("价格已保存，前台立即生效。");
    } catch (e) {
      setError(e.message);
    } finally {
      setSavingId("");
    }
  };

  const toggle = async (row) => {
    setTogglingId(row.id);
    setError("");
    try {
      const updated = await apiRequest(`/admin/prices/${encodeURIComponent(row.id)}`, {
        method: "PUT",
        body: JSON.stringify({
          price: row.configPrice,
          originalPrice: row.configOriginalPrice,
          isActive: !row.isActive
        })
      });
      setRows((current) => current.map((r) => r.id === row.id ? updated : r));
      setNotice(`${row.name} 已${updated.isActive ? "上架" : "下架"}。`);
    } catch (e) {
      setError(e.message);
    } finally {
      setTogglingId("");
    }
  };

  const reset = async (row) => {
    setTogglingId(row.id);
    setError("");
    try {
      await apiRequest(`/admin/prices/${encodeURIComponent(row.id)}`, { method: "DELETE" });
      setRows((current) => current.map((r) => r.id === row.id
        ? { ...r, configPrice: null, configOriginalPrice: null, isActive: true, updatedAtUtc: null }
        : r));
      setNotice(`${row.name} 已恢复默认配置（上架）。`);
    } catch (e) {
      setError(e.message);
    } finally {
      setTogglingId("");
    }
  };

  const renderRows = (list) => list.map((row) => <tr key={row.id} className={row.isActive ? "" : "price-row-off"}>
    <td>
      <strong>{row.name}</strong>
      <div className="price-id">{row.id}</div>
    </td>
    <td>{row.category}</td>
    <td className="price-num">{money(effective(row))}</td>
    <td className="price-num">{row.defaultOriginalPrice != null || row.configOriginalPrice != null ? money(effectiveOriginal(row)) : "—"}</td>
    <td>
      <label className="price-switch">
        <input
          type="checkbox"
          role="switch"
          checked={row.isActive}
          disabled={togglingId === row.id}
          onChange={() => toggle(row)}
        />
        <span>{row.isActive ? "上架" : "下架"}</span>
      </label>
    </td>
    <td className="order-time-cell">{formatTime(row.updatedAtUtc)}</td>
    <td className="price-actions">
      <button type="button" className="detail-link" onClick={() => openEdit(row)}>改价</button>
      {(row.configPrice != null || row.configOriginalPrice != null || !row.isActive) &&
        <button type="button" className="detail-link" disabled={togglingId === row.id} onClick={() => reset(row)}>恢复默认</button>}
    </td>
  </tr>);

  return <div className="admin-prices">
    <div className="page-intro">
      <SectionLabel>管理后台 · 价格管理</SectionLabel>
      <h1>价格管理</h1>
      <p>配置套餐与单项数据的售价、原价与上架状态。留空表示沿用默认价格；下架的商品不显示在定价页，也无法下单。修改后立即生效。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问价格管理。</div>}
    {isAuthenticated && !canManage && <div className="admin-message">当前账户没有价格管理权限。如需开通，请联系管理员。</div>}

    {canManage && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}
      {notice && <div className="success-message admin-feedback">{notice}</div>}

      <div className="admin-panel">
        <div className="admin-panel-head">
          <h2>商品定价</h2>
          <div className="variable-toolbar">
            <form className="orders-admin-search" onSubmit={(e) => e.preventDefault()}>
              <input type="search" value={query} onChange={(e) => setQuery(e.target.value)} placeholder="搜索商品名称 / 编号 / 分类…" />
            </form>
            <button type="button" className="button button-outline" onClick={load} disabled={busy}>刷新</button>
          </div>
        </div>

        <div className="table-scroll">
          <table className="data-table price-table">
            <thead>
              <tr><th>商品</th><th>分类</th><th>现价</th><th>原价</th><th>状态</th><th>更新时间</th><th>操作</th></tr>
            </thead>
            <tbody>
              {busy && rows.length === 0 && <tr><td colSpan={7} className="empty-state">正在加载…</td></tr>}
              {!busy && rows.length === 0 && <tr><td colSpan={7} className="empty-state">暂无商品。</td></tr>}
              {packages.length > 0 && <tr className="price-group-row"><td colSpan={7}>年度方案（{packages.length}）</td></tr>}
              {renderRows(packages)}
              {items.length > 0 && <tr className="price-group-row"><td colSpan={7}>单项数据（{items.length}）</td></tr>}
              {renderRows(items)}
            </tbody>
          </table>
        </div>
      </div>
    </>}

    {form && <div className="modal-backdrop" onClick={() => setForm(null)}>
      <div className="offer-modal variable-modal" onClick={(e) => e.stopPropagation()}>
        <div className="offer-modal-head">
          <strong>修改价格 · {form.name}</strong>
          <button type="button" className="modal-close" onClick={() => setForm(null)} aria-label="关闭">×</button>
        </div>
        <div className="offer-modal-body">
          <form className="variable-form" onSubmit={save}>
            <label>售价（元）
              <input type="number" min="0" step="0.01" value={form.price} required
                onChange={(e) => setForm({ ...form, price: e.target.value })} />
            </label>
            <label>原价（元，可选）
              <input type="number" min="0" step="0.01" value={form.originalPrice}
                placeholder="留空表示不显示原价"
                onChange={(e) => setForm({ ...form, originalPrice: e.target.value })} />
            </label>
            <div className="variable-form-actions">
              <button type="button" className="button button-outline" onClick={() => setForm(null)}>取消</button>
              <button type="submit" className="button button-lime" disabled={savingId === form.id}>保存</button>
            </div>
          </form>
        </div>
      </div>
    </div>}
  </div>;
}
