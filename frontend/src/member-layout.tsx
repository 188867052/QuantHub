import { Link, NavLink, Outlet } from "react-router-dom";
import { Layout } from "./site-layout";
import { usePurchase } from "./purchase-context";

const MEMBER_ICONS = {
  account: <><circle cx="12" cy="8" r="3.5" /><path d="M4.5 20a7.5 7.5 0 0 1 15 0" /></>,
  orders: <><path d="M6 3h9l4 4v14H5V3h1Z" /><path d="M14 3v5h5M8 12h8M8 16h8" /></>,
  data: <><ellipse cx="12" cy="5" rx="8" ry="3" /><path d="M4 5v7c0 1.7 3.6 3 8 3s8-1.3 8-3V5M4 12v7c0 1.7 3.6 3 8 3s8-1.3 8-3v-7" /></>,
  tickets: <><path d="M4 4h16v12H8l-4 4V4Z" /><path d="M8 9h8M8 12h5" /></>
};

function MemberIcon({ name }) {
  return <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
    {MEMBER_ICONS[name]}
  </svg>;
}

function MemberSidebar() {
  const { purchaseEnabled } = usePurchase();
  return <aside className="member-sidebar">
    <span className="sidebar-title">会员中心</span>
    <nav aria-label="会员中心导航">
      <NavLink to="/account" end className={({ isActive }) => isActive ? "sidebar-link active" : "sidebar-link"}>
        <MemberIcon name="account" /><span>我的账户</span>
      </NavLink>
      {purchaseEnabled && <NavLink to="/orders" className={({ isActive }) => isActive ? "sidebar-link active" : "sidebar-link"}>
        <MemberIcon name="orders" /><span>我的订单</span>
      </NavLink>}
      <NavLink to="/my-data" className={({ isActive }) => isActive ? "sidebar-link active" : "sidebar-link"}>
        <MemberIcon name="data" /><span>我的数据</span>
      </NavLink>
      <NavLink to="/my-tickets" className={({ isActive }) => isActive ? "sidebar-link active" : "sidebar-link"}>
        <MemberIcon name="tickets" /><span>我的工单</span>
      </NavLink>
    </nav>
    <Link className="sidebar-link member-sidebar-home" to="/">返回首页</Link>
  </aside>;
}

export default function MemberLayout() {
  return <Layout>
    <div className="member-layout page-shell">
      <MemberSidebar />
      <Outlet />
    </div>
  </Layout>;
}
