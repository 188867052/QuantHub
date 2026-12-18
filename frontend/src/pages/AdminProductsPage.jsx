import { useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { formatCount, formatMoney, formatTime, splitLines } from "../lib/format.js";
import { AdminFeedback, AdminModal, AdminPagination, AdminPermissionNotice, AdminSearchForm } from "../components/admin-ui.jsx";
import { useAdminList } from "../hooks/use-admin-list.js";

const emptyForm = () => ({
  id: "",
  name: "",
  kind: "Item",
  channel: "download",
  category: "",
  description: "",
  coverage: "",
  price: "",
  originalPrice: "",
  billing: "一次付费",
  tag: "",
  featured: false,
  exclusive: false,
  bundle: false,
  monthlyNote: "",
  historyNote: "",
  featuresText: "",
  detailText: "",
  creditText: "",
  isActive: true,
  sortOrder: 0
});

const fromRow = (row) => ({
  id: row.id,
  name: row.name,
  kind: row.kind,
  channel: row.channel || "download",
  category: row.category || "",
  description: row.description || "",
  coverage: row.coverage || "",
  price: String(row.price ?? 0),
  originalPrice: row.originalPrice == null ? "" : String(row.originalPrice),
  billing: row.billing || "一次付费",
  tag: row.tag || "",
  featured: !!row.featured,
  exclusive: !!row.exclusive,
  bundle: !!row.bundle,
  monthlyNote: row.monthlyNote || "",
  historyNote: row.historyNote || "",
  featuresText: (row.features || []).join("\n"),
  detailText: (row.detail || []).join("\n"),
  creditText: (row.creditCategories || []).join("\n"),
  isActive: row.isActive,
  sortOrder: row.sortOrder ?? 0
});

const toPayload = (form) => ({
  id: form.id.trim(),
  name: form.name.trim(),
  kind: form.kind,
  channel: form.channel.trim() || "download",
  category: form.category.trim(),
  description: form.description,
  coverage: form.coverage,
  price: Number(form.price) || 0,
  originalPrice: form.originalPrice.trim() === "" ? null : Number(form.originalPrice),
  billing: form.billing.trim() || "一次付费",
  tag: form.tag.trim() || null,
  featured: form.featured,
  exclusive: form.exclusive,
  bundle: form.bundle,
  monthlyNote: form.monthlyNote.trim() || null,
  historyNote: form.historyNote.trim() || null,
  features: splitLines(form.featuresText),
  detail: splitLines(form.detailText),
  creditCategories: splitLines(form.creditText),
  isActive: form.isActive,
  sortOrder: Number(form.sortOrder) || 0
});

export default function AdminProductsPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("products.manage");

  const [notice, setNotice] = useState("");
  const [form, setForm] = useState(null);
  const [isNew, setIsNew] = useState(false);
  const [saving, setSaving] = useState(false);
  const [busyId, setBusyId] = useState("");

  const list = useAdminList({ path: "/admin/products", enabled: canManage });
  const { items: rows, total, page, pageSize, totalPages, search, setSearch, appliedSearch, submitSearch, setPage, setPageSize, busy, error, setError, reload } = list;
  const packageCount = list.data?.packageCount ?? 0;
  const itemCount = list.data?.itemCount ?? 0;

  const packages = rows.filter((x) => x.kind === "Package");
  const items = rows.filter((x) => x.kind === "Item");

  const openCreate = () => {
    setNotice("");
    setIsNew(true);
    const blank = emptyForm();
    blank.sortOrder = appliedSearch ? 0 : total + 1;
    setForm(blank);
  };

  const openEdit = (row) => {
    setNotice("");
    setIsNew(false);
    setForm(fromRow(row));
  };

  const save = async (event) => {
    event.preventDefault();
    if (!form) return;
    const price = Number(form.price);
    if (!Number.isFinite(price) || price < 0) { setError("售价必须是非负数字。"); return; }
    if (form.originalPrice.trim() !== "") {
      const orig = Number(form.originalPrice);
      if (!Number.isFinite(orig) || orig < 0) { setError("原价必须是非负数字。"); return; }
    }
    setSaving(true);
    setError("");
    try {
      const payload = toPayload(form);
      if (isNew) {
        const created = await apiRequest("/admin/products", {
          method: "POST",
          body: JSON.stringify(payload)
        });
        setNotice(`商品「${created.name}」已新增，前台立即生效。`);
      } else {
        await apiRequest(`/admin/products/${encodeURIComponent(form.id)}`, {
          method: "PUT",
          body: JSON.stringify(payload)
        });
        setNotice("商品已保存，前台立即生效。");
      }
      setForm(null);
      reload();
    } catch (e) {
      setError(e.message);
    } finally {
      setSaving(false);
    }
  };

  const toggle = async (row) => {
    setBusyId(row.id);
    setError("");
    try {
      const updated = await apiRequest(`/admin/products/${encodeURIComponent(row.id)}/active`, {
        method: "PATCH",
        body: JSON.stringify({ isActive: !row.isActive })
      });
      reload();
      setNotice(`${row.name} 已${updated.isActive ? "上架" : "下架"}。`);
    } catch (e) {
      setError(e.message);
    } finally {
      setBusyId("");
    }
  };

  const remove = async (row) => {
    if (!window.confirm(`确定删除商品「${row.name}」？此操作不可撤销，历史订单不受影响。`)) return;
    setBusyId(row.id);
    setError("");
    try {
      await apiRequest(`/admin/products/${encodeURIComponent(row.id)}`, { method: "DELETE" });
      reload();
      setNotice(`商品「${row.name}」已删除。`);
    } catch (e) {
      setError(e.message);
    } finally {
      setBusyId("");
    }
  };

  const renderRows = (rowsToRender) => rowsToRender.map((row) => <tr key={row.id} className={row.isActive ? "" : "price-row-off"}>
    <td>
      <strong>{row.name}</strong>
      <div className="price-id">{row.id}</div>
    </td>
    <td>{row.category || "—"}</td>
    <td>{row.kind === "Package" ? "套餐" : "单项"}</td>
    <td className="price-num">{formatMoney(row.price)}</td>
    <td className="price-num">{row.originalPrice == null ? "—" : formatMoney(row.originalPrice)}</td>
    <td>
      <label className="price-switch">
        <input
          type="checkbox"
          role="switch"
          checked={row.isActive}
          disabled={busyId === row.id}
          onChange={() => toggle(row)}
        />
        <span>{row.isActive ? "上架" : "下架"}</span>
      </label>
    </td>
    <td className="order-time-cell">{formatTime(row.updatedAtUtc)}</td>
    <td className="price-actions">
      <button type="button" className="detail-link" onClick={() => openEdit(row)}>编辑</button>
      <button type="button" className="detail-link" disabled={busyId === row.id} onClick={() => remove(row)}>删除</button>
    </td>
  </tr>);

  return <div className="admin-prices">
    <div className="page-intro">
      <SectionLabel>管理后台 · 商品管理</SectionLabel>
      <h1>商品管理</h1>
      <p>维护定价页展示的全部商品：新增、编辑、删除，以及上架下架。前台展示与下单计价均以这里的数据为准，保存后立即生效。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="商品管理" />

    {canManage && <>
      <AdminFeedback error={error} notice={notice} />

      <div className="admin-panel">
        <div className="admin-panel-head">
          <h2>商品目录</h2>
          <div className="variable-toolbar">
            <AdminSearchForm
              value={search}
              onChange={setSearch}
              onSubmit={submitSearch}
              placeholder="名称 / 编号 / 分类 / 描述 / 适用范围…"
              busy={busy}
            />
            <button type="button" className="button button-outline" onClick={reload} disabled={busy}>刷新</button>
            <button type="button" className="button button-lime" onClick={openCreate}>+ 新增商品</button>
          </div>
        </div>

        <div className="table-scroll">
          <table className="data-table price-table">
            <thead>
              <tr><th>商品</th><th>分类</th><th>类型</th><th>现价</th><th>原价</th><th>状态</th><th>更新时间</th><th>操作</th></tr>
            </thead>
            <tbody>
              {busy && rows.length === 0 && <tr><td colSpan={8} className="empty-state">正在加载…</td></tr>}
              {!busy && rows.length === 0 && <tr><td colSpan={8} className="empty-state">{appliedSearch ? "没有符合条件的商品。" : "暂无商品，点击「+ 新增商品」创建。"}</td></tr>}
              {packages.length > 0 && <tr className="price-group-row"><td colSpan={8}>年度方案（{packageCount}）</td></tr>}
              {renderRows(packages)}
              {items.length > 0 && <tr className="price-group-row"><td colSpan={8}>单项数据（{itemCount}）</td></tr>}
              {renderRows(items)}
            </tbody>
          </table>
        </div>
        {total > 0 && <AdminPagination
          info={`第 ${page} / ${totalPages} 页 · 共 ${formatCount(total)} 件商品`}
          page={page}
          totalPages={totalPages}
          busy={busy}
          onPageChange={setPage}
          pageSize={pageSize}
          onPageSizeChange={setPageSize}
        />}
      </div>
    </>}

    {form && <AdminModal
      title={isNew ? "新增商品" : `编辑商品 · ${form.name}`}
      onClose={() => setForm(null)}
      className="variable-modal product-modal"
    >
          <form className="variable-form product-form" onSubmit={save}>
            <div className="product-form-grid cols-2">
              <label>商品编号（唯一，创建后不可改）
                <input type="text" value={form.id} required disabled={!isNew} maxLength={64}
                  placeholder="如 of_new_data" onChange={(e) => setForm({ ...form, id: e.target.value })} />
              </label>
              <label>商品名称
                <input type="text" value={form.name} required onChange={(e) => setForm({ ...form, name: e.target.value })} />
              </label>
            </div>
            <div className="product-form-grid cols-4">
              <label>类型
                <select value={form.kind} onChange={(e) => setForm({ ...form, kind: e.target.value })}>
                  <option value="Item">单项数据</option>
                  <option value="Package">套餐</option>
                </select>
              </label>
              <label>渠道
                <select value={form.channel} onChange={(e) => setForm({ ...form, channel: e.target.value })}>
                  <option value="download">网盘下载</option>
                  <option value="api">API</option>
                </select>
              </label>
              <label>分类
                <input type="text" value={form.category} onChange={(e) => setForm({ ...form, category: e.target.value })} placeholder="如 A 股行情与回测底座" />
              </label>
              <label>排序
                <input type="number" value={form.sortOrder} onChange={(e) => setForm({ ...form, sortOrder: e.target.value })} />
              </label>
            </div>
            <div className="product-form-grid cols-2">
              <label>描述
                <input type="text" value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
              </label>
              <label>覆盖区间
                <input type="text" value={form.coverage} onChange={(e) => setForm({ ...form, coverage: e.target.value })} placeholder="如 2001~至今" />
              </label>
            </div>
            <div className="product-form-grid cols-4">
              <label>售价（元）
                <input type="number" min="0" step="0.01" value={form.price} required onChange={(e) => setForm({ ...form, price: e.target.value })} />
              </label>
              <label>原价（元，可选）
                <input type="number" min="0" step="0.01" value={form.originalPrice} placeholder="留空不显示"
                  onChange={(e) => setForm({ ...form, originalPrice: e.target.value })} />
              </label>
              <label>计费方式
                <input type="text" value={form.billing} onChange={(e) => setForm({ ...form, billing: e.target.value })} />
              </label>
              <label>角标
                <input type="text" value={form.tag} onChange={(e) => setForm({ ...form, tag: e.target.value })} placeholder="如 入门首选" />
              </label>
            </div>
            <div className="product-form-grid cols-3">
              <label>卖点（每行一条）
                <textarea rows={5} value={form.featuresText} onChange={(e) => setForm({ ...form, featuresText: e.target.value })} />
              </label>
              <label>详情（每行一条）
                <textarea rows={5} value={form.detailText} onChange={(e) => setForm({ ...form, detailText: e.target.value })} />
              </label>
              <label>抵扣分类（每行一条，套餐用）
                <textarea rows={5} value={form.creditText} onChange={(e) => setForm({ ...form, creditText: e.target.value })} />
              </label>
            </div>
            <div className="product-form-grid cols-2">
              <label>月度备注
                <input type="text" value={form.monthlyNote} onChange={(e) => setForm({ ...form, monthlyNote: e.target.value })} />
              </label>
              <label>历史备注
                <input type="text" value={form.historyNote} onChange={(e) => setForm({ ...form, historyNote: e.target.value })} />
              </label>
            </div>
            <div className="product-checks">
              <label><input type="checkbox" checked={form.featured} onChange={(e) => setForm({ ...form, featured: e.target.checked })} /> 主推</label>
              <label><input type="checkbox" checked={form.exclusive} onChange={(e) => setForm({ ...form, exclusive: e.target.checked })} /> 独家</label>
              <label><input type="checkbox" checked={form.bundle} onChange={(e) => setForm({ ...form, bundle: e.target.checked })} /> 打包</label>
              <label><input type="checkbox" checked={form.isActive} onChange={(e) => setForm({ ...form, isActive: e.target.checked })} /> 上架</label>
            </div>
            <div className="variable-form-actions">
              <button type="button" className="button button-outline" onClick={() => setForm(null)}>取消</button>
              <button type="submit" className="button button-lime" disabled={saving}>{saving ? "保存中…" : "保存"}</button>
            </div>
          </form>
    </AdminModal>}
  </div>;
}
