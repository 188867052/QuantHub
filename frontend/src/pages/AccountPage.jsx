import { useCallback, useEffect, useState } from "react";
import { Link, useNavigate, useSearchParams } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { Layout, SectionLabel } from "../site-layout.jsx";

const money = (value) => `¥${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 2 })}`;

const DEMO_ACCOUNT = { email: "demo@quantfold.dev", password: "QuantFold2026" };

export default function AccountPage() {
  const { accountEmail, isAuthenticated, signIn, signOut } = useAuth();
  const navigate = useNavigate();
  const [params] = useSearchParams();
  const [mode, setMode] = useState("login");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const [orders, setOrders] = useState([]);
  const [ordersError, setOrdersError] = useState("");

  const loadOrders = useCallback(() => {
    if (!isAuthenticated) { setOrders([]); return; }
    apiRequest("/orders").then((result) => { setOrders(result); setOrdersError(""); }).catch((e) => setOrdersError(e.message));
  }, [isAuthenticated]);
  useEffect(loadOrders, [loadOrders]);

  const submit = async (event) => {
    event.preventDefault();
    setBusy(true); setError(""); setMessage("");
    try {
      const result = await apiRequest(`/auth/${mode}`, { method: "POST", body: JSON.stringify({ email, password }) });
      signIn(result.accessToken, result.email);
      const next = params.get("next");
      if (next && next.startsWith("/")) navigate(next);
      else setMessage(`已登录为 ${result.email}`);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  };

  const signInDemo = async () => {
    setEmail(DEMO_ACCOUNT.email);
    setPassword(DEMO_ACCOUNT.password);
    setBusy(true); setError(""); setMessage("");
    try {
      const result = await apiRequest("/auth/login", { method: "POST", body: JSON.stringify(DEMO_ACCOUNT) });
      signIn(result.accessToken, result.email);
      setMessage(`已使用演示账户登录（${result.email}）。`);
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
        {mode === "login" && <div className="account-demo">
          <div><SectionLabel>DEMO ACCOUNT</SectionLabel><p>{DEMO_ACCOUNT.email} · {DEMO_ACCOUNT.password}</p></div>
          <button type="button" className="button button-outline" onClick={signInDemo} disabled={busy}>一键登录演示账户 <span>↗</span></button>
        </div>}
        <p className="account-disclaimer">演示项目未集成邮箱验证、找回密码与支付能力。部署前请配置邮件服务和账户策略。</p>
      </>}
    </div>

    {isAuthenticated && <section className="order-history">
      <div className="order-history-head"><SectionLabel>购买记录</SectionLabel><h2>我的订单</h2><p>演示订单不产生真实付款或发货。</p></div>
      {ordersError && <div className="inline-error">{ordersError}</div>}
      {orders.length === 0 && !ordersError && <div className="empty-state">还没有订单。<Link to="/pricing">去挑选数据 ↗</Link></div>}
      {orders.map((order) => <article className="order-item" key={order.id}>
        <div className="order-item-top"><strong>{order.orderNo}</strong><span>{new Date(order.createdAtUtc).toLocaleString("zh-CN")}</span></div>
        <p>{order.items.map((item) => item.name).join("、")}</p>
        <div className="order-item-foot"><span>{order.items.length} 项 · {order.status === "Confirmed" ? "已确认（演示）" : order.status}</span><strong>{money(order.totalAmount)}</strong></div>
        {order.creditAmount > 0 && <small>原价 {money(order.listAmount)} · 已购抵扣 {money(order.creditAmount)}</small>}
      </article>)}
    </section>}
  </main></Layout>;
}
