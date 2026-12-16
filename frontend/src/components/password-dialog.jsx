import { useEffect, useState } from "react";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";

/** Opens the change-password dialog from anywhere in the app. */
export function openPasswordDialog() {
  window.dispatchEvent(new Event("qf:open-password"));
}

export default function PasswordDialog() {
  const { accountEmail, signIn } = useAuth();
  const [open, setOpen] = useState(false);
  const [pwd, setPwd] = useState({ current: "", next: "", confirm: "" });
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  useEffect(() => {
    const show = () => {
      setOpen(true);
      setPwd({ current: "", next: "", confirm: "" });
      setError(""); setMessage("");
    };
    const onKey = (event) => { if (event.key === "Escape") setOpen(false); };
    window.addEventListener("qf:open-password", show);
    window.addEventListener("keydown", onKey);
    return () => {
      window.removeEventListener("qf:open-password", show);
      window.removeEventListener("keydown", onKey);
    };
  }, []);

  const update = (field) => (event) => {
    setPwd((current) => ({ ...current, [field]: event.target.value }));
    setError(""); setMessage("");
  };

  const submit = async (event) => {
    event.preventDefault();
    setError(""); setMessage("");
    if (pwd.next !== pwd.confirm) { setError("两次输入的新密码不一致。"); return; }
    if (pwd.next.length < 10) { setError("新密码至少需要 10 个字符。"); return; }
    if (pwd.next === pwd.current) { setError("新密码不能与当前密码相同。"); return; }
    setBusy(true);
    try {
      const result = await apiRequest("/auth/password", {
        method: "PUT",
        body: JSON.stringify({ currentPassword: pwd.current, newPassword: pwd.next, confirmPassword: pwd.confirm })
      });
      signIn(result.accessToken, result.email);
      setPwd({ current: "", next: "", confirm: "" });
      setMessage("密码已更新，当前会话已刷新，其他设备需重新登录。");
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  };

  if (!open) return null;

  return <div className="modal-backdrop" onMouseDown={(event) => { if (event.target === event.currentTarget) setOpen(false); }}>
    <div className="password-dialog" role="dialog" aria-modal="true" aria-labelledby="password-dialog-title">
      <button type="button" className="modal-close" onClick={() => setOpen(false)} aria-label="关闭">×</button>
      <div className="password-dialog-head">
        <span className="popover-label">ACCOUNT SECURITY</span>
        <h2 id="password-dialog-title">修改密码</h2>
        <p>当前账户：{accountEmail} · 更新后其他设备需重新登录。</p>
      </div>
      <form className="account-form" onSubmit={submit}>
        <label>当前密码<input type="password" autoComplete="current-password" required maxLength="128" value={pwd.current} onChange={update("current")} placeholder="输入当前密码" /></label>
        <label>新密码<input type="password" autoComplete="new-password" required minLength="10" maxLength="128" value={pwd.next} onChange={update("next")} placeholder="至少 10 个字符" /></label>
        <label>确认新密码<input type="password" autoComplete="new-password" required minLength="10" maxLength="128" value={pwd.confirm} onChange={update("confirm")} placeholder="再次输入新密码" /></label>
        {error && <div className="inline-error">{error}</div>}
        {message && <div className="success-message">{message}</div>}
        <button className="button button-lime full-width" disabled={busy}>{busy ? "处理中…" : "更新密码"} <span>↗</span></button>
      </form>
    </div>
  </div>;
}
