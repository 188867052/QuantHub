import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { formatCount, formatTime } from "../lib/format.js";
import { AdminFeedback, AdminModal, AdminPagination, AdminPermissionNotice, AdminSearchForm } from "../components/admin-ui.jsx";
import { useAdminList } from "../hooks/use-admin-list.js";

const EMPTY_FORM = { variableName: "", variableValue: "", valueType: "string", description: "", isSecret: false };
const DEMO_LOGIN_VARIABLE = "DemoAccount.OneClickLoginEnabled";

export default function AdminVariablesPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManage = isAuthenticated && hasPermission("system.variables.manage");

  const list = useAdminList({ path: "/admin/system-variables", enabled: canManage });
  const { items, total, page, pageSize, totalPages, search, setSearch, submitSearch, setPage, setPageSize, busy, error, setError, reload } = list;
  const [demoLoginEnabled, setDemoLoginEnabled] = useState(true);
  const [form, setForm] = useState(null);
  const [editingName, setEditingName] = useState(null);
  const [savingDemoLogin, setSavingDemoLogin] = useState(false);
  const [notice, setNotice] = useState("");
  const [configTick, setConfigTick] = useState(0);

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    apiRequest("/admin/system-variables/demo-login")
      .then((enabled) => { if (active) setDemoLoginEnabled(Boolean(enabled)); })
      .catch((e) => { if (active) setError(e.message); });
    return () => { active = false; };
  }, [canManage, configTick, setError]);

  const flash = (msg) => { setNotice(msg); setTimeout(() => setNotice(""), 4000); };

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
      setConfigTick((t) => t + 1);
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
      reload();
    } catch (e) { setError(e.message); }
  };

  const removeItem = async (item) => {
    if (!window.confirm(`确定删除变量「${item.variableName}」吗？`)) return;
    setError("");
    try {
      await apiRequest(`/admin/system-variables?name=${encodeURIComponent(item.variableName)}`, { method: "DELETE" });
      flash("变量已删除。");
      reload();
    } catch (e) { setError(e.message); }
  };

  return <div className="admin-shell sync-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · SYSTEM VARIABLES</SectionLabel>
      <h1>系统变量</h1>
      <p>集中维护运行时开关与参数。Token 凭据请在独立的 Token 管理模块维护。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="系统变量" />

    {canManage && <>
      <AdminFeedback error={error} notice={notice} />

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
            <AdminSearchForm
              value={search}
              onChange={setSearch}
              onSubmit={submitSearch}
              placeholder="搜索变量名或说明…"
              busy={busy}
            />
            <button type="button" className="button button-outline" onClick={reload}>刷新</button>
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
        {total > 0 && <AdminPagination
          info={`第 ${page} / ${totalPages} 页 · 共 ${formatCount(total)} 个变量`}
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
      title={editingName ? `编辑变量 · ${editingName}` : "新增变量"}
      onClose={() => setForm(null)}
      className="variable-modal"
    >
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
    </AdminModal>}
  </div>;
}
