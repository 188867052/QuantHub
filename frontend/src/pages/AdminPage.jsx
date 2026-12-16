import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { Layout, SectionLabel } from "../site-layout.jsx";

const ticketStatuses = [
  ["Submitted", "待处理"],
  ["InProgress", "处理中"],
  ["Resolved", "已解决"],
  ["Closed", "已关闭"]
];

export default function AdminPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManageRoles = isAuthenticated && hasPermission("roles.manage");
  const canManageUsers = isAuthenticated && hasPermission("users.manage");
  const canManageTickets = isAuthenticated && hasPermission("tickets.manage");
  const canOpenAdmin = canManageRoles || canManageUsers || canManageTickets;
  const [roles, setRoles] = useState([]);
  const [permissions, setPermissions] = useState([]);
  const [users, setUsers] = useState([]);
  const [tickets, setTickets] = useState([]);
  const [selectedRoleKey, setSelectedRoleKey] = useState("");
  const [newRoleKey, setNewRoleKey] = useState("");
  const [newRoleName, setNewRoleName] = useState("");
  const [newRoleDescription, setNewRoleDescription] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  const selectedRole = useMemo(
    () => roles.find((role) => role.roleKey === selectedRoleKey),
    [roles, selectedRoleKey]
  );

  useEffect(() => {
    if (!canOpenAdmin) return undefined;
    let active = true;
    const load = async () => {
      setBusy(true);
      setError("");
      try {
        const [loadedRoles, loadedPermissions, loadedUsers, loadedTickets] = await Promise.all([
          canManageRoles ? apiRequest("/admin/roles") : Promise.resolve([]),
          canManageRoles ? apiRequest("/admin/permissions") : Promise.resolve([]),
          canManageUsers ? apiRequest("/admin/users") : Promise.resolve([]),
          canManageTickets ? apiRequest("/admin/tickets") : Promise.resolve([])
        ]);
        if (!active) return;
        setRoles(loadedRoles);
        setPermissions(loadedPermissions);
        setUsers(loadedUsers);
        setTickets(loadedTickets);
        setSelectedRoleKey((current) => current || loadedRoles[0]?.roleKey || "");
      } catch (requestError) {
        if (active) setError(requestError.message);
      } finally {
        if (active) setBusy(false);
      }
    };
    load();
    return () => { active = false; };
  }, [canOpenAdmin, canManageRoles, canManageUsers, canManageTickets]);

  const saveRolePermissions = async (event) => {
    event.preventDefault();
    if (!selectedRole) return;
    setBusy(true);
    setError("");
    setNotice("");
    try {
      const updated = await apiRequest(`/admin/roles/${encodeURIComponent(selectedRole.roleKey)}/permissions`, {
        method: "PUT",
        body: JSON.stringify({ permissionKeys: selectedRole.permissionKeys })
      });
      setRoles((current) => current.map((role) => role.roleKey === updated.roleKey ? updated : role));
      setNotice("角色权限已保存。");
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setBusy(false);
    }
  };

  const createRole = async (event) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    setNotice("");
    try {
      const created = await apiRequest("/admin/roles", {
        method: "POST",
        body: JSON.stringify({
          roleKey: newRoleKey,
          displayName: newRoleName,
          description: newRoleDescription
        })
      });
      setRoles((current) => [...current, created].sort((a, b) => a.roleKey.localeCompare(b.roleKey)));
      setSelectedRoleKey(created.roleKey);
      setNewRoleKey("");
      setNewRoleName("");
      setNewRoleDescription("");
      setNotice("新角色已创建，请为角色勾选所需权限。");
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setBusy(false);
    }
  };

  const setRolePermission = (permissionKey, checked) => {
    setRoles((current) => current.map((role) => role.roleKey !== selectedRoleKey
      ? role
      : {
          ...role,
          permissionKeys: checked
            ? [...role.permissionKeys, permissionKey]
            : role.permissionKeys.filter((key) => key !== permissionKey)
        }));
  };

  const saveUserRoles = async (user) => {
    setBusy(true);
    setError("");
    setNotice("");
    try {
      await apiRequest(`/admin/users/${user.id}/roles`, {
        method: "PUT",
        body: JSON.stringify({ roleKeys: user.roleKeys })
      });
      setNotice(`${user.email} 的角色已更新。`);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setBusy(false);
    }
  };

  const setUserRole = (userId, roleKey, checked) => {
    setUsers((current) => current.map((user) => user.id !== userId
      ? user
      : {
          ...user,
          roleKeys: checked
            ? [...user.roleKeys, roleKey]
            : user.roleKeys.filter((key) => key !== roleKey)
        }));
  };

  const updateTicketStatus = async (ticketId, status) => {
    setError("");
    setNotice("");
    try {
      await apiRequest(`/admin/tickets/${ticketId}/status`, {
        method: "PATCH",
        body: JSON.stringify({ status })
      });
      setTickets((current) => current.map((ticket) => ticket.id === ticketId ? { ...ticket, status } : ticket));
      setNotice("工单状态已更新。");
    } catch (requestError) {
      setError(requestError.message);
    }
  };

  return <Layout><main className="page-shell admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN</SectionLabel>
      <h1>管理后台</h1>
      <p>集中配置角色权限、账户角色与客户工单。</p>
    </div>
    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问管理后台。</div>}
    {isAuthenticated && !canOpenAdmin && <div className="admin-message">当前账户没有管理权限。如需开通，请联系管理员。</div>}
    {canOpenAdmin && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}
      {notice && <div className="success-message admin-feedback">{notice}</div>}
      {busy && <div className="admin-loading">正在处理…</div>}

      {canManageRoles && <section className="admin-panel">
        <div className="admin-panel-heading"><div><SectionLabel>ACCESS CONTROL</SectionLabel><h2>角色与权限</h2></div></div>
        <div className="admin-role-layout">
          <div className="admin-role-list">
            {roles.map((role) => <button
              type="button"
              key={role.roleKey}
              className={selectedRoleKey === role.roleKey ? "admin-role-choice is-active" : "admin-role-choice"}
              onClick={() => setSelectedRoleKey(role.roleKey)}
            ><strong>{role.displayName}</strong><small>{role.roleKey}</small></button>)}
          </div>
          {selectedRole && <form className="admin-role-editor" onSubmit={saveRolePermissions}>
            <h3>{selectedRole.displayName}</h3>
            <p>{selectedRole.description}</p>
            <div className="admin-check-list">
              {permissions.map((permission) => <label className="admin-check" key={permission.permissionKey}>
                <input
                  type="checkbox"
                  checked={selectedRole.permissionKeys.includes(permission.permissionKey)}
                  onChange={(event) => setRolePermission(permission.permissionKey, event.target.checked)}
                />
                <span><strong>{permission.displayName}</strong><small>{permission.description} · {permission.permissionKey}</small></span>
              </label>)}
            </div>
            <button className="button button-lime" disabled={busy}>保存权限</button>
          </form>}
        </div>
        <form className="admin-create-role" onSubmit={createRole}>
          <h3>创建角色</h3>
          <div className="admin-form-grid">
            <label>角色标识<input required pattern="[a-z][a-z0-9-]{1,63}" maxLength="64" value={newRoleKey} onChange={(event) => setNewRoleKey(event.target.value)} placeholder="例如 analyst" /></label>
            <label>角色名称<input required maxLength="120" value={newRoleName} onChange={(event) => setNewRoleName(event.target.value)} placeholder="例如研究员" /></label>
            <label className="admin-description-field">说明<input required maxLength="500" value={newRoleDescription} onChange={(event) => setNewRoleDescription(event.target.value)} placeholder="说明该角色的用途" /></label>
          </div>
          <button className="button button-outline" disabled={busy}>创建角色</button>
        </form>
      </section>}

      {canManageUsers && <section className="admin-panel">
        <div className="admin-panel-heading"><div><SectionLabel>ACCOUNT ACCESS</SectionLabel><h2>用户角色分配</h2></div></div>
        {users.length === 0 && <p className="admin-empty">还没有注册用户。</p>}
        <div className="admin-user-list">
          {users.map((user) => <article className="admin-user-card" key={user.id}>
            <div className="admin-user-head"><strong>{user.email}</strong><span>用户 #{user.id}</span></div>
            <div className="admin-role-chips">{roles.map((role) => <label className="admin-check admin-role-check" key={role.roleKey}>
              <input
                type="checkbox"
                checked={user.roleKeys.includes(role.roleKey)}
                onChange={(event) => setUserRole(user.id, role.roleKey, event.target.checked)}
              />
              <span>{role.displayName}</span>
            </label>)}</div>
            <button className="button button-outline" disabled={busy} onClick={() => saveUserRoles(user)}>保存用户角色</button>
          </article>)}
        </div>
      </section>}

      {canManageTickets && <section className="admin-panel">
        <div className="admin-panel-heading"><div><SectionLabel>CUSTOMER CARE</SectionLabel><h2>客户工单</h2></div><span className="admin-count">最近 {tickets.length} 条</span></div>
        {tickets.length === 0 && <p className="admin-empty">目前没有客户工单。</p>}
        <div className="admin-ticket-list">
          {tickets.map((ticket) => <article className="admin-ticket-card" key={ticket.id}>
            <div className="admin-ticket-top"><div><span className="admin-ticket-type">{ticket.type === "CustomData" ? "定制数据" : "客服咨询"}</span><h3>{ticket.subject}</h3></div><time>{new Date(ticket.createdAtUtc).toLocaleString("zh-CN")}</time></div>
            <p className="admin-ticket-owner">{ticket.userEmail}</p>
            <p className="admin-ticket-message">{ticket.message}</p>
            {(ticket.market || ticket.symbols || ticket.frequency) && <div className="admin-ticket-meta">
              {ticket.market && <span>市场：{ticket.market}</span>}
              {ticket.symbols && <span>标的：{ticket.symbols}</span>}
              {ticket.frequency && <span>频率：{ticket.frequency}</span>}
              {ticket.dateFrom && <span>起始：{ticket.dateFrom}</span>}
              {ticket.dateTo && <span>结束：{ticket.dateTo}</span>}
            </div>}
            <label className="admin-status">工单状态
              <select value={ticket.status} onChange={(event) => updateTicketStatus(ticket.id, event.target.value)}>
                {ticketStatuses.map(([value, label]) => <option value={value} key={value}>{label}</option>)}
              </select>
            </label>
          </article>)}
        </div>
      </section>}
    </>}
  </main></Layout>;
}
