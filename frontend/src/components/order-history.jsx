import { useCallback, useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const money = (value) => `¥${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 2 })}`;

export default function OrderHistory() {
  const { isAuthenticated } = useAuth();
  const [orders, setOrders] = useState([]);
  const [ordersError, setOrdersError] = useState("");

  const loadOrders = useCallback(() => {
    if (!isAuthenticated) { setOrders([]); return; }
    apiRequest("/orders").then((result) => { setOrders(result); setOrdersError(""); }).catch((e) => setOrdersError(e.message));
  }, [isAuthenticated]);
  useEffect(loadOrders, [loadOrders]);

  if (!isAuthenticated) return null;

  return <section className="order-history">
    <div className="order-history-head"><SectionLabel>购买记录</SectionLabel><h2>我的订单</h2><p>演示订单不产生真实付款或发货。</p></div>
    {ordersError && <div className="inline-error">{ordersError}</div>}
    {orders.length === 0 && !ordersError && <div className="empty-state">还没有订单。<Link to="/pricing">去挑选数据 ↗</Link></div>}
    {orders.map((order) => <article className="order-item" key={order.id}>
      <div className="order-item-top"><strong>{order.orderNo}</strong><span>{new Date(order.createdAtUtc).toLocaleString("zh-CN")}</span></div>
      <p>{order.items.map((item) => item.name).join("、")}</p>
      <div className="order-item-foot"><span>{order.items.length} 项 · {order.status === "Confirmed" ? "已确认（演示）" : order.status}</span><strong>{money(order.totalAmount)}</strong></div>
      {order.creditAmount > 0 && <small>原价 {money(order.listAmount)} · 已购抵扣 {money(order.creditAmount)}</small>}
    </article>)}
  </section>;
}
