import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const money = (value) => `¥${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 2 })}`;
const formatTime = (value) => new Date(value).toLocaleString("zh-CN");
const statusLabel = (status) => ({ Confirmed: "已确认", Submitted: "待确认", Cancelled: "已取消", Refunded: "已退款" }[status] ?? status);

const STATUS_OPTIONS = [
  ["", "全部"],
  ["Confirmed", "已确认"],
  ["Submitted", "待确认"],
  ["Cancelled", "已取消"]
];

function statusClass(status) {
  return `order-status order-status-${(status || "unknown").toLowerCase()}`;
}

function OrderAmounts({ order }) {
  return <div className="order-amounts">
    {order.creditAmount > 0 && <span className="order-amount-sub">原价 {money(order.listAmount)} · 抵扣 {money(order.creditAmount)}</span>}
    <strong className="order-amount-total">{money(order.totalAmount)}</strong>
  </div>;
}

export default function AdminOrdersPage() {
  const { isAuthenticated, hasPermission, signOut } = useAuth();
  const canManage = isAuthenticated && hasPermission("orders.manage");
  const [orders, setOrders] = useState([]);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [status, setStatus] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (!canManage) return undefined;
    let active = true;
    const params = new URLSearchParams();
    if (status) params.set("status", status);
    if (appliedSearch) params.set("search", appliedSearch);
    setBusy(true);
    apiRequest(`/admin/orders?${params.toString()}`)
      .then((result) => { if (active) { setOrders(result); setError(""); } })
      .catch((requestError) => {
        if (!active) return;
        if (requestError.status === 401) signOut();
        else setError(requestError.message);
      })
      .finally(() => { if (active) setBusy(false); });
    return () => { active = false; };
  }, [canManage, status, appliedSearch, signOut]);

  const stats = useMemo(() => {
    const customers = new Set(orders.map((o) => o.userEmail)).size;
    const revenue = orders.reduce((sum, o) => sum + Number(o.totalAmount ?? 0), 0);
    const credit = orders.reduce((sum, o) => sum + Number(o.creditAmount ?? 0), 0);
    return { count: orders.length, customers, revenue, credit };
  }, [orders]);

  const submitSearch = (event) => {
    event.preventDefault();
    setAppliedSearch(search.trim());
  };

  return <div className="admin-shell orders-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · ORDERS</SectionLabel>
      <h1>订单管理</h1>
      <p>查看全部客户的演示订单，按订单号或邮箱检索。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    {!isAuthenticated && <div className="admin-message">请先<Link to="/account">登录</Link>后访问订单管理。</div>}
    {isAuthenticated && !canManage && <div className="admin-message">当前账户没有订单管理权限。如需开通，请联系管理员。</div>}

    {canManage && <>
      {error && <div className="inline-error admin-feedback">{error}</div>}
      {busy && <div className="admin-loading">正在加载订单…</div>}

      <div className="orders-admin-stats">
        <div className="stat-card"><span>订单数</span><strong>{stats.count}</strong></div>
        <div className="stat-card"><span>客户数</span><strong>{stats.customers}</strong></div>
        <div className="stat-card"><span>总收入</span><strong>{money(stats.revenue)}</strong></div>
        <div className="stat-card"><span>抵扣总额</span><strong>{money(stats.credit)}</strong></div>
      </div>

      <div className="orders-admin-toolbar">
        <form className="orders-admin-search" onSubmit={submitSearch}>
          <input
            type="search"
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            placeholder="搜索订单号或客户邮箱…"
            aria-label="搜索订单"
          />
          <button type="submit" className="button button-outline">搜索</button>
        </form>
        <div className="orders-admin-filters">
          {STATUS_OPTIONS.map(([value, label]) => <button
            type="button"
            key={value || "all"}
            className={status === value ? "filter-pill on" : "filter-pill"}
            onClick={() => setStatus(value)}
          >{label}</button>)}
        </div>
      </div>

      {orders.length === 0 && !error && <div className="empty-state">{appliedSearch || status ? "没有符合条件的订单。" : "目前还没有订单。"}</div>}

      {orders.length > 0 && <>
        <div className="table-scroll orders-admin-table">
          <table className="data-table">
            <thead>
              <tr>
                <th>订单号</th>
                <th>客户</th>
                <th>状态</th>
                <th>商品</th>
                <th>金额</th>
                <th>下单时间</th>
              </tr>
            </thead>
            <tbody>
              {orders.map((order) => <tr key={order.id}>
                <td className="order-no-cell">{order.orderNo}</td>
                <td>{order.userEmail}</td>
                <td><span className={statusClass(order.status)}>{statusLabel(order.status)}</span></td>
                <td className="order-items-cell">
                  <span className="order-item-count">{order.items.length} 项</span>
                  <span className="order-item-names">{order.items.map((i) => i.name).join("、")}</span>
                </td>
                <td><OrderAmounts order={order} /></td>
                <td className="order-time-cell">{formatTime(order.createdAtUtc)}</td>
              </tr>)}
            </tbody>
          </table>
        </div>

        <div className="orders-admin-cards">
          {orders.map((order) => <article className="order-item" key={order.id}>
            <div className="order-item-top">
              <strong className="order-no-cell">{order.orderNo}</strong>
              <span className={statusClass(order.status)}>{statusLabel(order.status)}</span>
            </div>
            <p className="order-item-customer">{order.userEmail}</p>
            <p>{order.items.length} 项 · {order.items.map((i) => i.name).join("、")}</p>
            <div className="order-item-foot"><span>{formatTime(order.createdAtUtc)}</span><OrderAmounts order={order} /></div>
          </article>)}
        </div>
      </>}
    </>}
  </div>;
}
