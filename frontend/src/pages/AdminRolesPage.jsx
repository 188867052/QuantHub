import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

export default function AdminRolesPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  const canManageRoles = isAuthenticated && hasPermission("roles.manage");
  const [roles, setRoles] = useState([]);
  const [permissions, setPermissions] = useState([]);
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
    if (!canManageRoles) return undefined;
    let active = true;
    const load = async () => {
      setBusy(true);
      setError("");
      try {
        const [loadedRoles, loadedPermissions] = await Promise.all([
          apiRequest("/admin/roles"),
          apiRequest("/admin/permissions")
        ]);
        if (!active) return;
        setRoles(loadedRoles);
        setPermissions(loadedPermissions);
        setSelectedRoleKey((current) => current || loadedRoles[0]?.roleKey || "");
      } catch (requestError) {
        if (active) setError(requestError.message);
      } finally {
        if (active) setBusy(false);
      }
    };
    load();
    return () => { active = false; };
  }, [canManageRoles]);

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

  return (
    <div className="admin-shell">
      <div className="admin-heading">
        <SectionLabel>QUANTFOLD ADMIN · ROLES</SectionLabel>
        <h1>角色与权限</h1>
        <p>配置角色及其权限分配。</p>
      </div>
      {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问。</div>}
      {isAuthenticated && !canManageRoles && <div className="admin-message">当前账户没有角色与权限管理权限。</div>}
      {canManageRoles && <>
        {error && <div className="inline-error admin-feedback">{error}</div>}
        {notice && <div className="success-message admin-feedback">{notice}</div>}
        {busy && <div className="admin-loading">正在处理…</div>}

        <section className="admin-panel">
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
        </section>
      </>}
    </div>
  );
}
