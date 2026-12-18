import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { AdminFeedback, AdminPagination, PageSizeSelect } from "../components/admin-ui.jsx";
import { useAdminList } from "../hooks/use-admin-list.js";

export default function AdminUsersPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManageUsers = isAuthenticated && hasPermission("users.manage");
  const [roles, setRoles] = useState([]);
  const [notice, setNotice] = useState("");
  const [saving, setSaving] = useState(false);
  const list = useAdminList({ path: "/admin/users", enabled: canManageUsers });
  const { items: users, total, page, pageSize, totalPages, search, setSearch, appliedSearch, submitSearch, setPage, setPageSize, busy: listBusy, error, setError, mutate } = list;
  // 保存角色期间与原实现一样禁用搜索、每页条数与分页按钮。
  const busy = listBusy || saving;

  useEffect(() => {
    if (!canManageUsers) return undefined;
    let active = true;
    apiRequest("/admin/roles")
      .then((result) => { if (active) setRoles(result); })
      .catch(() => {});
    return () => { active = false; };
  }, [canManageUsers]);

  const setUserRole = (userId, roleKey, checked) => {
    mutate((previous) => ({
      ...previous,
      items: previous.items.map((user) => user.id !== userId
        ? user
        : {
            ...user,
            roleKeys: checked
              ? [...user.roleKeys, roleKey]
              : user.roleKeys.filter((key) => key !== roleKey)
          })
    }));
  };

  const saveUserRoles = async (user) => {
    setSaving(true);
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
      setSaving(false);
    }
  };

  return (
    <div className="admin-shell">
      <div className="admin-heading">
        <SectionLabel>QUANTFOLD ADMIN · USERS</SectionLabel>
        <h1>用户角色</h1>
        <p>为用户分配或移除角色。</p>
      </div>
      {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问。</div>}
      {isAuthenticated && !canManageUsers && <div className="admin-message">当前账户没有用户角色管理权限。</div>}
      {canManageUsers && <>
        <AdminFeedback error={error} notice={notice} />

        <div className="admin-users-toolbar">
          <form className="admin-users-search" onSubmit={(event) => { event.preventDefault(); submitSearch(search); }}>
            <input
              type="search"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
              placeholder="按邮箱搜索用户…"
              aria-label="搜索用户"
            />
            <button type="submit" className="button button-outline" disabled={busy}>搜索</button>
          </form>
          <PageSizeSelect value={pageSize} onChange={setPageSize} disabled={busy} />
        </div>

        <section className="admin-panel">
          <div className="admin-panel-heading"><div /><span className="admin-count">共 {total} 个用户</span></div>
          {busy && users.length === 0 && <p className="admin-empty">正在加载用户…</p>}
          {!busy && users.length === 0 && <p className="admin-empty">{appliedSearch ? "没有匹配的用户。" : "还没有注册用户。"}</p>}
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

          {total > 0 && <AdminPagination
            info={`第 ${page} / ${totalPages} 页 · 共 ${total} 个用户`}
            page={page}
            totalPages={totalPages}
            busy={busy}
            onPageChange={setPage}
          />}
        </section>
      </>}
    </div>
  );
}
