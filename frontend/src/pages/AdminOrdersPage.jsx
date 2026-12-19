import { useState } from "react";
import { Link } from "react-router-dom";
import { apiDownload, saveBlob, toQuery } from "../api.js";
import { useAuth } from "../app-context.jsx";
import { SectionLabel } from "../site-layout.jsx";
import { formatCount, formatMoney, formatTime } from "../lib/format.js";
import { AdminFeedback, AdminPagination, AdminPermissionNotice, AdminSearchForm, StatCards } from "../components/admin-ui.jsx";
import { useAdminList } from "../hooks/use-admin-list.js";
import { useFlashNotice } from "../hooks/use-flash-notice.js";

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
    {order.creditAmount > 0 && <span className="order-amount-sub">原价 {formatMoney(order.listAmount)} · 抵扣 {formatMoney(order.creditAmount)}</span>}
    <strong className="order-amount-total">{formatMoney(order.totalAmount)}</strong>
  </div>;
}

export default function AdminOrdersPage() {
  const { isAuthenticated, hasPermission, signOut } = useAuth();
  const canManage = isAuthenticated && hasPermission("orders.manage");
  const [status, setStatus] = useState("");
  const [exporting, setExporting] = useState(false);
  const [notice, flash] = useFlashNotice();
  const list = useAdminList({
    path: "/admin/orders",
    enabled: canManage,
    filters: { status },
    onUnauthorized: signOut
  });
  const { items: orders, total, page, pageSize, totalPages, search, setSearch, appliedSearch, submitSearch, setPage, setPageSize, busy, error, setError } = list;
  const stats = list.data?.stats ?? { count: 0, customers: 0, revenue: 0, credit: 0 };

  // 导出全部符合当前搜索与状态筛选的订单（不只当前页），与列表筛选口径保持一致。
  const exportExcel = async () => {
    if (exporting) return;
    setError("");
    setExporting(true);
    try {
      const query = toQuery({ status, search: appliedSearch });
      const { blob, fileName } = await apiDownload(`/admin/orders/export${query ? `?${query}` : ""}`);
      saveBlob(blob, fileName || "订单.xlsx");
      flash(`已导出 ${formatCount(total)} 条订单。`);
    } catch (requestError) {
      if (requestError.status === 401) signOut();
      else setError(requestError.message);
    } finally {
      setExporting(false);
    }
  };

  return <div className="admin-shell orders-admin-shell">
    <div className="admin-heading">
      <SectionLabel>QUANTFOLD ADMIN · ORDERS</SectionLabel>
      <h1>订单管理</h1>
      <p>查看全部客户的演示订单，按订单号或邮箱检索。</p>
      <p className="orders-admin-back"><Link to="/admin">← 返回管理后台</Link></p>
    </div>

    <AdminPermissionNotice signedIn={isAuthenticated} allowed={canManage} feature="订单管理" />

    {canManage && <>
      <AdminFeedback error={error} notice={notice} />
      {busy && <div className="admin-loading">正在加载订单…</div>}

      <StatCards items={[
        { label: "订单数", value: stats.count },
        { label: "客户数", value: stats.customers },
        { label: "总收入", value: formatMoney(stats.revenue) },
        { label: "抵扣总额", value: formatMoney(stats.credit) }
      ]} />

      <div className="orders-admin-toolbar">
        <AdminSearchForm
          value={search}
          onChange={setSearch}
          onSubmit={submitSearch}
          placeholder="搜索订单号或客户邮箱…"
          inputLabel="搜索订单"
        />
        <div className="orders-admin-actions">
          <div className="orders-admin-filters">
            {STATUS_OPTIONS.map(([value, label]) => <button
              type="button"
              key={value || "all"}
              className={status === value ? "filter-pill on" : "filter-pill"}
              onClick={() => { setStatus(value); setPage(1); }}
            >{label}</button>)}
          </div>
          <button
            type="button"
            className="button button-outline orders-admin-export"
            onClick={exportExcel}
            disabled={busy || exporting || total === 0}
            title="按当前搜索与状态筛选导出全部订单（不限于当前页）为 Excel"
          >{exporting ? "导出中…" : "导出 Excel"}</button>
        </div>
      </div>

      {orders.length === 0 && !error && !busy && <div className="empty-state">{appliedSearch || status ? "没有符合条件的订单。" : "目前还没有订单。"}</div>}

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
                <td className="order-amount-cell"><OrderAmounts order={order} /></td>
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
      {total > 0 && <AdminPagination
        info={`第 ${page} / ${totalPages} 页 · 共 ${formatCount(total)} 条订单`}
        page={page}
        totalPages={totalPages}
        busy={busy}
        onPageChange={setPage}
        pageSize={pageSize}
        onPageSizeChange={(size) => { setPageSize(size); setPage(1); }}
      />}
    </>}
  </div>;
}
