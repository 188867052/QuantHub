import { useState } from "react";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { Layout, SectionLabel } from "../site-layout.jsx";

export default function AccountPage() {
  const { accountEmail, isAuthenticated, signIn, signOut } = useAuth();
  const [mode, setMode] = useState("login");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  const submit = async (event) => {
    event.preventDefault();
    setBusy(true); setError(""); setMessage("");
    try {
      const result = await apiRequest(`/auth/${mode}`, { method: "POST", body: JSON.stringify({ email, password }) });
      signIn(result.accessToken, result.email);
      setMessage(`已登录为 ${result.email}`);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  };

  const handleSignOut = () => {
    signOut();
    setMessage("已退出登录。");
  };

  return <Layout><main className="account-shell">
    <div className="account-card">
      <div className="account-icon">q</div>
      {isAuthenticated ? <><SectionLabel>账户已连接</SectionLabel><h1>欢迎回来。</h1><p>{accountEmail ? `当前账户：${accountEmail}` : "你的访问令牌保存在当前浏览器中。"}</p>{message && <div className="success-message">{message}</div>}<button className="button button-outline full-width" onClick={handleSignOut}>退出登录</button></> :
      <><SectionLabel>QUANTFOLD ACCOUNT</SectionLabel><h1>{mode === "login" ? "继续你的研究。" : "创建研究账户。"}</h1><p>使用邮箱登录，管理你的数据访问。</p>
        <form className="account-form" onSubmit={submit}><label>邮箱地址<input type="email" autoComplete="email" required value={email} onChange={(event) => setEmail(event.target.value)} placeholder="name@example.com" /></label><label>密码<input type="password" autoComplete={mode === "login" ? "current-password" : "new-password"} required minLength={mode === "login" ? 1 : 10} maxLength="128" value={password} onChange={(event) => setPassword(event.target.value)} placeholder={mode === "login" ? "输入密码" : "至少 10 个字符"} /></label>{error && <div className="inline-error">{error}</div>}{message && <div className="success-message">{message}</div>}<button className="button button-lime full-width" disabled={busy}>{busy ? "处理中…" : mode === "login" ? "登录账户" : "创建账户"} <span>↗</span></button></form>
        <div className="account-switch">{mode === "login" ? "还没有账户？" : "已经有账户？"}<button onClick={() => { setMode(mode === "login" ? "register" : "login"); setError(""); }}>{mode === "login" ? "立即注册" : "返回登录"}</button></div>
        <p className="account-disclaimer">演示项目未集成邮箱验证、找回密码与支付能力。部署前请配置邮件服务和账户策略。</p>
      </>}
    </div>
  </main></Layout>;
}
