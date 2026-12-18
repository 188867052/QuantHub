import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";

const PAGE_SIZE_OPTIONS = [10, 20, 50];

const money = (value) => `¥${Number(value ?? 0).toLocaleString("zh-CN", { maximumFractionDigits: 2 })}`;
const formatTime = (value) => new Date(value).toLocaleString("zh-CN", { hour12: false });
const statusLabel = (status) => ({ Confirmed: "已确认（演示）", Submitted: "待确认", Cancelled: "已取消" }[status] ?? status);
const kindLabel = (kind) => ({ Package: "套餐", Item: "单品", Dataset: "数据" }[kind] ?? kind);

function statusClass(status) {
  return `order-status order-status-${(status || "unknown").toLowerCase()}`;
}

export default function OrderHistory({ showHeading = true }) {
  const { isAuthenticated, signOut } = useAuth();
  const [orders, setOrders] = useState([]);
  const [total, setTotal] = useState(0);
  const [totalAmount, setTotalAmount] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(PAGE_SIZE_OPTIONS[0]);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (!isAuthenticated) {
      setOrders([]);
      setTotal(0);
      setTotalAmount(0);
      return undefined;
    }

    let active = true;
    setLoading(true);
    setError("");
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (appliedSearch) params.set("search", appliedSearch);
    apiRequest(`/orders?${params.toString()}`)
      .then((result) => {
        if (!active) return;
        setOrders(result.items ?? []);
        setTotal(result.total ?? 0);
        setTotalAmount(result.totalAmount ?? 0);
        setError("");
      })
      .catch((requestError) => {
        if (!active) return;
        if (requestError.status === 401) signOut();
        else setError(requestError.message);
      })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [isAuthenticated, signOut, page, pageSize, appliedSearch]);

  if (!isAuthenticated) return null;

  const totalPages = Math.max(1, Math.ceil(total / pageSize));
  const submitSearch = (event) => {
    event.preventDefault();
    const nextSearch = search.trim();
    setPage(1);
    setAppliedSearch(nextSearch);
  };
  const resetSearch = () => {
    setSearch("");
    setAppliedSearch("");
    setPage(1);
  };

  return <section className="order-history">
    {showHeading && <div className="order-history-head">
      <SectionLabel>购买记录</SectionLabel>
      <h2>我的订单</h2>
      <p>演示订单不产生真实付款或发货。</p>
    </div>}

    {total > 0 && <div className="order-history-summary">
      <span>{appliedSearch ? `匹配到 ${total} 笔订单` : `共 ${total} 笔订单`}</span>
      <span>累计实付 <strong>{money(totalAmount)}</strong></span>
    </div>}

    <div className="order-history-toolbar">
      <form className="orders-admin-search order-history-search" onSubmit={submitSearch}>
        <input
          type="search"
          value={search}
          maxLength={100}
          onChange={(event) => setSearch(event.target.value)}
          placeholder="搜索订单号、数据名称或编号…"
          aria-label="搜索我的订单"
        />
        <button type="submit" className="button button-outline">搜索</button>
        <button type="button" className="button button-outline" onClick={resetSearch} disabled={!search && !appliedSearch}>重置</button>
      </form>
      <label className="admin-page-size">每页
        <select value={pageSize} onChange={(event) => { setPageSize(Number(event.target.value)); setPage(1); }}>
          {PAGE_SIZE_OPTIONS.map((size) => <option value={size} key={size}>{size}</option>)}
        </select>
      </label>
    </div>

    {error && <div className="inline-error">{error}</div>}
    {loading && !error && <div className="loading-row">正在加载订单…</div>}
    {!loading && total === 0 && !error && (
      <div className="empty-state">{appliedSearch ? "没有找到匹配的订单。" : "还没有订单。"} <Link to="/pricing">去挑选数据 ↗</Link></div>
    )}

    {!loading && !error && orders.map((order) => <article className="order-item" key={order.id}>
      <div className="order-item-top">
        <strong className="order-no-cell">{order.orderNo}</strong>
        <div className="order-item-top-right">
          <span className={statusClass(order.status)}>{statusLabel(order.status)}</span>
          <span>{formatTime(order.createdAtUtc)}</span>
        </div>
      </div>
      <ul className="order-line-list">
        {order.items.map((item) => <li key={item.offerId}>
          <span className="order-line-kind">{kindLabel(item.kind)}</span>
          <span className="order-line-name">{item.name}</span>
          <span className="order-line-price">{money(item.price)}</span>
        </li>)}
      </ul>
      <div className="order-item-foot">
        <span>{order.items.length} 项</span>
        <div className="order-amounts">
          {order.creditAmount > 0 && <span className="order-amount-sub">原价 {money(order.listAmount)} · 抵扣 {money(order.creditAmount)}</span>}
          <strong className="order-amount-total">{money(order.totalAmount)}</strong>
        </div>
      </div>
    </article>)}

    <div className="admin-pagination order-history-pagination">
      <span className="admin-pagination-info">第 {page} / {totalPages} 页 · 共 {total} 笔订单</span>
      <div className="admin-pagination-controls">
        <button type="button" className="button button-outline" disabled={page <= 1 || loading}
          onClick={() => setPage((current) => Math.max(1, current - 1))}>上一页</button>
        <button type="button" className="button button-outline" disabled={page >= totalPages || loading}
          onClick={() => setPage((current) => Math.min(totalPages, current + 1))}>下一页</button>
      </div>
    </div>
  </section>;
}
