import { useEffect, useState } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { Layout, SectionLabel } from "../site-layout";

const DEMO_ACCOUNT = { email: "demo@quantfold.dev", password: "QuantFold2026" };

/** 独立的登录 / 注册页面：不属于会员中心，不带左侧会员导航。 */
export default function LoginPage() {
  const { isAuthenticated, signIn } = useAuth();
  const navigate = useNavigate();
  const [params] = useSearchParams();
  const [mode, setMode] = useState("login");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [demoLoginEnabled, setDemoLoginEnabled] = useState(false);
  const [demoLoginError, setDemoLoginError] = useState("");
  const [ssoLoginUrl, setSsoLoginUrl] = useState("");

  const destination = () => {
    const next = params.get("next");
    // 只允许站内绝对路径，避免 next=//evil.com 造成开放重定向。
    return next && next.startsWith("/") && !next.startsWith("//") ? next : "/account";
  };

  useEffect(() => {
    if (isAuthenticated) navigate(destination(), { replace: true });
  }, [isAuthenticated]);

  useEffect(() => {
    let active = true;
    apiRequest("/auth/demo-login-enabled")
      .then((result) => { if (active) setDemoLoginEnabled(result.enabled); })
      .catch((err) => { if (active) setDemoLoginError(err.message); });
    apiRequest("/auth/sso/config")
      .then((result) => { if (active && result.enabled) setSsoLoginUrl(result.loginUrl); })
      .catch(() => {});
    return () => { active = false; };
  }, []);

  const completeSignIn = (result) => {
    signIn(result.accessToken, result.email);
    navigate(destination(), { replace: true });
  };

  const submit = async (event) => {
    event.preventDefault();
    setBusy(true); setError("");
    try {
      const result = await apiRequest(`/auth/${mode}`, { method: "POST", body: JSON.stringify({ email, password }) });
      completeSignIn(result);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  };

  const signInDemo = async () => {
    setBusy(true); setError("");
    try {
      const result = await apiRequest("/auth/login", { method: "POST", body: JSON.stringify(DEMO_ACCOUNT) });
      completeSignIn(result);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  };

  return <Layout>
    <main className="account-shell">
      <div className="account-card">
        <div className="account-icon">q</div>
        <SectionLabel>MEMBER CENTER · ACCOUNT</SectionLabel>
        <h1>{mode === "login" ? "继续你的研究。" : "创建研究账户。"}</h1>
        <p>使用邮箱登录，管理你的数据访问。</p>
        <form className="account-form" onSubmit={submit}>
          <label>邮箱地址<input type="email" autoComplete="email" required value={email} onChange={(event) => setEmail(event.target.value)} placeholder="name@example.com" /></label>
          <label>密码<input type="password" autoComplete={mode === "login" ? "current-password" : "new-password"} required minLength={mode === "login" ? 1 : 10} maxLength={128} value={password} onChange={(event) => setPassword(event.target.value)} placeholder={mode === "login" ? "输入密码" : "至少 10 个字符"} /></label>
          {error && <div className="inline-error">{error}</div>}
          <button className="button button-lime full-width" disabled={busy}>{busy ? "处理中…" : mode === "login" ? "登录账户" : "创建账户"} <span>↗</span></button>
        </form>
        {ssoLoginUrl && <button type="button" className="button button-outline full-width sso-entry" onClick={() => {
          const next = destination();
          const state = Math.random().toString(36).slice(2);
          sessionStorage.setItem("qf_sso_state", state);
          window.location.href = `${ssoLoginUrl}&state=${encodeURIComponent(state)}&next=${encodeURIComponent(next)}`;
        }}>使用统一身份认证（SSO）登录 <span>↗</span></button>}
        <div className="account-switch">{mode === "login" ? "还没有账户？" : "已经有账户？"}<button onClick={() => { setMode(mode === "login" ? "register" : "login"); setError(""); }}>{mode === "login" ? "立即注册" : "返回登录"}</button></div>
        {demoLoginError && <div className="inline-error">{demoLoginError}</div>}
        {mode === "login" && demoLoginEnabled && <div className="account-demo">
          <div><SectionLabel>DEMO ACCOUNT</SectionLabel><p>{DEMO_ACCOUNT.email} · {DEMO_ACCOUNT.password}</p></div>
          <button type="button" className="button button-outline" onClick={signInDemo} disabled={busy}>一键登录演示账户 <span>↗</span></button>
        </div>}
        <p className="account-disclaimer">演示项目未集成邮箱验证、找回密码与支付能力。部署前请配置邮件服务和账户策略。</p>
      </div>
    </main>
  </Layout>;
}
