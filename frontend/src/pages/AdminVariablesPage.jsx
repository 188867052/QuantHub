import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

// 后端时间字段为 UTC 但未带时区标记，按 UTC 解析后再转本地时区显示。
const formatTime = (value) => {
  if (!value) return "—";
  const raw = typeof value === "string" && !/(Z|[+-]\d{2}:?\d{2})$/i.test(value) ? `${value}Z` : value;
  const date = new Date(raw);
  return Number.isNaN(date.getTime()) ? "—" : date.toLocaleString("zh-CN", { hour12: false });
};
const EMPTY_FORM = { variableName: "", variableValue: "", valueType: "string", description: "", isSecret: false };
const DEMO_LOGIN_VARIABLE = "DemoAccount.OneClickLoginEnabled";
const PAGE_SIZE_OPTIONS = [10, 20, 50];

export default function AdminVariablesPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("system.variables.manage");

  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [demoLoginEnabled, setDemoLoginEnabled] = useState(true);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [form, setForm] = useState(null);
  const [editingName, setEditingName] = useState(null);
  const [busy, setBusy] = useState(false);
  const [savingDemoLogin, setSavingDemoLogin] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [reloadTick, setReloadTick] = useState(0);

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    setBusy(true);
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (appliedSearch) params.set("search", appliedSearch);
    apiRequest(`/admin/system-variables?${params.toString()}`)
      .then((data) => {
        if (active) {
          setItems(data.items ?? []);
          setTotal(data.total ?? 0);
          setPage(data.page ?? page);
          setError("");
        }
      })
      .catch((e) => { if (active) setError(e.message); })
      .finally(() => { if (active) setBusy(false); });
    return () => { active = false; };
  }, [canManage, appliedSearch, page, pageSize, reloadTick]);

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    apiRequest("/admin/system-variables/demo-login")
      .then((enabled) => { if (active) setDemoLoginEnabled(Boolean(enabled)); })
      .catch((e) => { if (active) setError(e.message); });
    return () => { active = false; };
  }, [canManage, reloadTick]);

  const flash = (msg) => { setNotice(msg); setTimeout(() => setNotice(""), 4000); };
  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  const saveDemoLoginEnabled = async (enabled) => {
    setError("");
    setSavingDemoLogin(true);
    try {
      await apiRequest("/admin/system-variables", {
        method: "POST",
        body: JSON.stringify({
          variableName: DEMO_LOGIN_VARIABLE,
          variableValue: String(enabled),
          valueType: "bool",
          description: "是否允许在登录页一键登录演示账户",
          isSecret: false
        })
      });
      setDemoLoginEnabled(enabled);
      flash(enabled ? "演示账户一键登录已启用。" : "演示账户一键登录已关闭。");
      setReloadTick((t) => t + 1);
    } catch (e) { setError(e.message); }
    finally { setSavingDemoLogin(false); }
  };

  const openCreate = (preset) => {
    setEditingName(null);
    setForm({ ...EMPTY_FORM, ...preset });
  };

  const openEdit = (item) => {
    setEditingName(item.variableName);
    setForm({
      variableName: item.variableName,
      variableValue: item.isSecret ? "" : item.variableValue,
      valueType: item.valueType ?? "string",
      description: item.description ?? "",
      isSecret: item.isSecret
    });
  };

  const submitForm = async (event) => {
    event.preventDefault();
    setError("");
    try {
      await apiRequest("/admin/system-variables", {
        method: "POST",
        body: JSON.stringify({
          variableName: form.variableName.trim(),
          variableValue: form.variableValue,
          valueType: form.valueType,
          description: form.description,
          isSecret: form.isSecret
        })
      });
      flash(editingName ? "变量已更新。" : "变量已保存。");
      setForm(null);
      setReloadTick((t) => t + 1);
    } catch (e) { setError(e.message); }
  };

  const removeItem = async (item) => {
    if (!window.confirm(`确定删除变量「${item.variableName}」吗？`)) return;
    setError("");
    try {
      await apiRequest(`/admin/system-variables?name=${encodeURIComponent(item.variableName)}`, { method: "DELETE" });
      flash("变量已删除。");
      setReloadTick((t) => t + 1);
    } catch (e) { setError(e.message); }
  };

  return <div className="admin-shell sync-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · SYSTEM VARIABLES</SectionLabel>
      <h1>系统变量</h1>
      <p>集中维护运行时开关与参数。Token 凭据请在独立的 Token 管理模块维护。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问系统变量。</div>}
    {isAuthenticated && !canManage && <div className="admin-message">当前账户没有系统变量管理权限。如需开通，请联系管理员。</div>}

    {canManage && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}
      {notice && <div className="success-message admin-feedback">{notice}</div>}

      <div className="admin-panel">
        <div className="admin-panel-head"><h2>演示账户登录</h2></div>
        <label className="variable-check">
          <input
            type="checkbox"
            role="switch"
            checked={demoLoginEnabled}
            disabled={savingDemoLogin || busy}
            onChange={(event) => saveDemoLoginEnabled(event.target.checked)}
          />
          允许在登录页一键登录演示账户
        </label>
        <p className="variable-hint">关闭后，登录页不显示一键登录按钮，服务端也会拒绝演示账户登录。</p>
      </div>

      <div className="admin-panel">
        <div className="admin-panel-head">
          <h2>变量列表</h2>
          <div className="variable-toolbar">
            <form className="orders-admin-search" onSubmit={(e) => { e.preventDefault(); setAppliedSearch(search.trim()); setPage(1); }}>
              <input type="search" value={search} onChange={(e) => setSearch(e.target.value)} placeholder="搜索变量名或说明…" />
              <button type="submit" className="button button-outline" disabled={busy}>搜索</button>
            </form>
            <button type="button" className="button button-outline" onClick={() => setReloadTick((t) => t + 1)}>刷新</button>
            <button type="button" className="button button-lime" onClick={() => openCreate()}>新增变量</button>
          </div>
        </div>

        <div className="table-scroll">
          <table className="data-table">
            <thead>
              <tr><th>变量名</th><th>值</th><th>类型</th><th>说明</th><th>更新时间</th><th>操作</th></tr>
            </thead>
            <tbody>
              {busy && items.length === 0 && <tr><td colSpan={6} className="empty-state">正在加载…</td></tr>}
              {!busy && items.length === 0 && <tr><td colSpan={6} className="empty-state">暂无系统变量。</td></tr>}
              {items.map((item) => <tr key={item.variableName}>
                <td><code>{item.variableName}</code></td>
                <td className="variable-value-cell">
                  {item.isSecret
                    ? <span className="variable-secret">{item.isConfigured ? item.variableValue : "未配置"}</span>
                    : <span title={item.variableValue}>{item.variableValue || "—"}</span>}
                </td>
                <td>{item.valueType ?? "string"}</td>
                <td className="variable-desc-cell" title={item.description ?? ""}>{item.description || "—"}</td>
                <td className="order-time-cell">{formatTime(item.updatedAtUtc)}</td>
                <td>
                  <button type="button" className="detail-link" onClick={() => openEdit(item)}>编辑</button>
                  <button type="button" className="detail-link" onClick={() => removeItem(item)}>删除</button>
                </td>
              </tr>)}
            </tbody>
          </table>
        </div>
        {total > 0 && <div className="admin-pagination">
          <span className="admin-pagination-info">第 {page} / {totalPages} 页 · 共 {total.toLocaleString("zh-CN")} 个变量</span>
          <label className="admin-page-size">每页
            <select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }} disabled={busy}>
              {PAGE_SIZE_OPTIONS.map((size) => <option value={size} key={size}>{size}</option>)}
            </select>
          </label>
          <div className="admin-pagination-controls">
            <button type="button" className="button button-outline" onClick={() => setPage((value) => Math.max(1, value - 1))} disabled={page <= 1 || busy}>上一页</button>
            <button type="button" className="button button-outline" onClick={() => setPage((value) => Math.min(totalPages, value + 1))} disabled={page >= totalPages || busy}>下一页</button>
          </div>
        </div>}
      </div>
    </>}

    {form && <div className="modal-backdrop" onClick={() => setForm(null)}>
      <div className="offer-modal variable-modal" onClick={(e) => e.stopPropagation()}>
        <div className="offer-modal-head">
          <strong>{editingName ? `编辑变量 · ${editingName}` : "新增变量"}</strong>
          <button type="button" className="modal-close" onClick={() => setForm(null)} aria-label="关闭">×</button>
        </div>
        <div className="offer-modal-body">
          <form className="variable-form" onSubmit={submitForm}>
            <label>变量名
              <input value={form.variableName} readOnly={Boolean(editingName)} required maxLength={120}
                placeholder="例如 Tushare.Token"
                onChange={(e) => setForm({ ...form, variableName: e.target.value })} />
            </label>
            <label>值
              {form.valueType === "bool"
                ? <input
                    type="checkbox"
                    checked={form.variableValue.toLowerCase() === "true"}
                    onChange={(e) => setForm({ ...form, variableValue: String(e.target.checked) })}
                  />
                : <input value={form.variableValue}
                    type={form.isSecret ? "password" : "text"}
                    placeholder={editingName && form.isSecret ? "留空表示不修改" : "变量值"}
                    onChange={(e) => setForm({ ...form, variableValue: e.target.value })} />}
            </label>
            <label>类型
              <select value={form.valueType} onChange={(e) => setForm({ ...form, valueType: e.target.value })}>
                <option value="string">string</option>
                <option value="int">int</option>
                <option value="bool">bool</option>
              </select>
            </label>
            <label>说明
              <input value={form.description} maxLength={300} placeholder="用途说明（可选）"
                onChange={(e) => setForm({ ...form, description: e.target.value })} />
            </label>
            <label className="variable-check">
              <input type="checkbox" checked={form.isSecret} onChange={(e) => setForm({ ...form, isSecret: e.target.checked })} />
              敏感变量（列表与接口返回时脱敏，编辑留空则保留原值）
            </label>
            <div className="variable-form-actions">
              <button type="button" className="button button-outline" onClick={() => setForm(null)}>取消</button>
              <button type="submit" className="button button-lime">保存</button>
            </div>
          </form>
        </div>
      </div>
    </div>}
  </div>;
}
