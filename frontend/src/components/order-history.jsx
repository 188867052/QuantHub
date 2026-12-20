import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest, toQuery } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { PAGE_SIZE_OPTIONS, formatMoney, formatTime } from "../lib/format.js";
import { memberOrderStatusLabel, orderKindLabel, orderStatusClass } from "../lib/orders.js";
import { AdminPagination, PageSizeSelect } from "./admin-ui.jsx";

/** 订单金额：原价/抵扣与实付，会员订单页与后台订单页共用。 */
export function OrderAmounts({ order }) {
  return <div className="order-amounts">
    {order.creditAmount > 0 && <span className="order-amount-sub">原价 {formatMoney(order.listAmount)} · 抵扣 {formatMoney(order.creditAmount)}</span>}
    <strong className="order-amount-total">{formatMoney(order.totalAmount)}</strong>
  </div>;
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
    apiRequest(`/orders?${toQuery({ page, pageSize, search: appliedSearch })}`)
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
      <span>累计实付 <strong>{formatMoney(totalAmount)}</strong></span>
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
      <PageSizeSelect value={pageSize} onChange={(size) => { setPageSize(size); setPage(1); }} />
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
          <span className={orderStatusClass(order.status)}>{memberOrderStatusLabel(order.status)}</span>
          <span>{formatTime(order.createdAtUtc)}</span>
        </div>
      </div>
      <ul className="order-line-list">
        {order.items.map((item) => <li key={item.offerId}>
          <span className="order-line-kind">{orderKindLabel(item.kind)}</span>
          <span className="order-line-name">{item.name}</span>
          <span className="order-line-price">{formatMoney(item.price)}</span>
        </li>)}
      </ul>
      <div className="order-item-foot">
        <span>{order.items.length} 项</span>
        <OrderAmounts order={order} />
      </div>
    </article>)}

    <AdminPagination className="order-history-pagination"
      info={`第 ${page} / ${totalPages} 页 · 共 ${total} 笔订单`}
      page={page} totalPages={totalPages} busy={loading} onPageChange={setPage} />
  </section>;
}
