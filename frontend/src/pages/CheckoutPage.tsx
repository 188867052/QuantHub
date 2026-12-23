import { useCallback, useEffect, useMemo, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { Layout, SectionLabel } from "../site-layout";
import { formatMoney } from "../lib/format";
import { planKindLabel } from "../lib/orders";
import { SsoLoginLink } from "../components/sso-login-link";

export default function CheckoutPage() {
  const [params] = useSearchParams();
  const ids = useMemo(() => (params.get("offer") ?? "").split(",").map((x) => x.trim()).filter(Boolean), [params]);
  const key = ids.join(",");
  const { isAuthenticated, accountEmail } = useAuth();
  const [quote, setQuote] = useState(null);
  const [state, setState] = useState("loading");
  const [error, setError] = useState("");
  const [order, setOrder] = useState(null);
  const [submitting, setSubmitting] = useState(false);

  const loadQuote = useCallback(() => {
    if (!key) { setState("empty"); return; }
    setState("loading");
    setError("");
    apiRequest("/orders/quote", { method: "POST", body: JSON.stringify({ offerIds: key.split(",") }) })
      .then((result) => { setQuote(result); setState("ready"); })
      .catch((e) => { setError(e.message); setState("error"); });
  }, [key]);
  useEffect(loadQuote, [loadQuote, isAuthenticated]);

  const submit = async () => {
    setSubmitting(true);
    setError("");
    try {
      const result = await apiRequest("/orders", { method: "POST", body: JSON.stringify({ offerIds: key.split(",") }) });
      setOrder(result);
    } catch (e) {
      setError(e.message);
    } finally {
      setSubmitting(false);
    }
  };

  return <Layout><main className="page-shell checkout-page">
    <div className="page-intro centered-intro"><SectionLabel>确认订单</SectionLabel><h1>{order ? "订单已生成。" : "再确认一下你要的数据。"}</h1><p>{order ? "这是演示订单，不会扣款或发货。" : "数据会记到当前账号名下，可在我的订单页面查看记录。"}</p></div>

    {state === "empty" && <div className="checkout-card"><p className="checkout-hint">没有选择任何商品。</p><Link className="button button-lime" to="/pricing">返回购买页 <span>↗</span></Link></div>}
    {state === "loading" && <div className="checkout-card"><p className="checkout-hint">正在核价…</p></div>}
    {state === "error" && <div className="checkout-card"><p className="checkout-hint">{error}</p><button type="button" className="button button-outline" onClick={loadQuote}>重新核价</button></div>}

    {state === "ready" && !order && <div className="checkout-card">
      <div className="checkout-head"><h2>订单明细</h2><span>{quote.items.length} 项</span></div>
      <div className="checkout-lines">{quote.items.map((item) => <div className="checkout-line" key={item.offerId}>
        <div><strong>{item.name}</strong><small>{item.billing}</small></div><span>{formatMoney(item.price)}</span>
      </div>)}</div>
      <div className="checkout-total"><span>合计</span><strong>{formatMoney(quote.totalAmount)}</strong></div>
      {quote.creditAmount > 0 && <div className="checkout-credit">
        <b>已为你抵扣此前付过的金额</b>
        <p>原价 {formatMoney(quote.listPrice)}，抵扣 {formatMoney(quote.creditAmount)}，实付 {formatMoney(quote.totalAmount)}。</p>
      </div>}
      {(quote.alreadyOwned?.length ?? 0) > 0 && <div className="checkout-warning">已拥有：{quote.alreadyOwned.join("、")}，请返回购买页取消勾选。</div>}
      {!quote.signedIn && <div className="checkout-warning">请先登录后再提交订单。<SsoLoginLink className="sso-link-button" next={`/checkout?offer=${key}`}>去登录 ↗</SsoLoginLink></div>}
      {quote.signedIn && <div className="checkout-email"><span>发货到</span><strong>{accountEmail || "当前账号"}</strong></div>}
      {error && <div className="checkout-warning">{error}</div>}
      <button className="button button-lime full-width" type="button" disabled={!quote.signedIn || (quote.alreadyOwned?.length ?? 0) > 0 || submitting} onClick={submit}>
        {submitting ? "正在生成…" : "确认生成演示订单"} <span>↗</span>
      </button>
      <p className="checkout-note">演示环境不接入支付，也不会产生真实扣款、发货或权限变更。价格与权益仅用于页面展示。</p>
      <Link className="checkout-back" to="/pricing">← 返回购买页继续挑选</Link>
    </div>}

    {order && <div className="checkout-card">
      <div className="checkout-success"><span>✓</span><h2>演示订单已生成</h2><p>订单号 {order.orderNo}</p></div>
      <div className="checkout-lines">{order.items.map((item) => <div className="checkout-line" key={item.offerId}>
        <div><strong>{item.name}</strong><small>{planKindLabel(item.kind)}</small></div><span>{formatMoney(item.price)}</span>
      </div>)}</div>
      {order.creditAmount > 0 && <p className="checkout-credit-line">原价 {formatMoney(order.listAmount)} · 已购抵扣 {formatMoney(order.creditAmount)}</p>}
      <div className="checkout-total"><span>合计（演示）</span><strong>{formatMoney(order.totalAmount)}</strong></div>
      <div className="checkout-actions"><Link className="button button-lime" to="/orders">查看我的订单 <span>↗</span></Link><Link className="button button-outline" to="/pricing">继续挑选数据</Link></div>
    </div>}
  </main></Layout>;
}
