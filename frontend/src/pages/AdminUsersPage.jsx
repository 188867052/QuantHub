import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const PAGE_SIZE_OPTIONS = [10, 20, 50];

export default function AdminUsersPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManageUsers = isAuthenticated && hasPermission("users.manage");
  const [roles, setRoles] = useState([]);
  const [users, setUsers] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(20);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  useEffect(() => {
    if (!canManageUsers) return undefined;
    let active = true;
    apiRequest("/admin/roles")
      .then((result) => { if (active) setRoles(result); })
      .catch(() => {});
    return () => { active = false; };
  }, [canManageUsers]);

  useEffect(() => {
    if (!canManageUsers) return undefined;
    let active = true;
    const load = async () => {
      setBusy(true);
      setError("");
      try {
        const params = new URLSearchParams();
        params.set("page", String(page));
        params.set("pageSize", String(pageSize));
        if (appliedSearch) params.set("search", appliedSearch);
        const result = await apiRequest(`/admin/users?${params.toString()}`);
        if (!active) return;
        setUsers(Array.isArray(result.items) ? result.items : []);
        setTotal(typeof result.total === "number" ? result.total : 0);
      } catch (requestError) {
        if (active) setError(requestError.message);
      } finally {
        if (active) setBusy(false);
      }
    };
    load();
    return () => { active = false; };
  }, [canManageUsers, appliedSearch, page, pageSize]);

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

  const submitSearch = (event) => {
    event.preventDefault();
    setAppliedSearch(search.trim());
    setPage(1);
  };

  const changePageSize = (event) => {
    setPageSize(Number(event.target.value));
    setPage(1);
  };

  const totalPages = Math.max(1, Math.ceil(total / pageSize));
  const goPrev = () => setPage((current) => Math.max(1, current - 1));
  const goNext = () => setPage((current) => Math.min(totalPages, current + 1));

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
        {error && <div className="inline-error admin-feedback">{error}</div>}
        {notice && <div className="success-message admin-feedback">{notice}</div>}

        <div className="admin-users-toolbar">
          <form className="admin-users-search" onSubmit={submitSearch}>
            <input
              type="search"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
              placeholder="按邮箱搜索用户…"
              aria-label="搜索用户"
            />
            <button type="submit" className="button button-outline" disabled={busy}>搜索</button>
          </form>
          <label className="admin-page-size">每页
            <select value={pageSize} onChange={changePageSize} disabled={busy}>
              {PAGE_SIZE_OPTIONS.map((size) => <option value={size} key={size}>{size}</option>)}
            </select>
          </label>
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

          {total > 0 && <div className="admin-pagination">
            <span className="admin-pagination-info">第 {page} / {totalPages} 页 · 共 {total} 个用户</span>
            <div className="admin-pagination-controls">
              <button type="button" className="button button-outline" onClick={goPrev} disabled={page <= 1 || busy}>上一页</button>
              <button type="button" className="button button-outline" onClick={goNext} disabled={page >= totalPages || busy}>下一页</button>
            </div>
          </div>}
        </section>
      </>}
    </div>
  );
}
