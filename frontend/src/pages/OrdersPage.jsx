import { Link } from "react-router-dom";
import { Layout, SectionLabel } from "../site-layout.jsx";
import { useAuth } from "../app-context.jsx";
import OrderHistory from "../components/order-history.jsx";

export default function OrdersPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  return <Layout><main className="page-shell orders-page">
    <SectionLabel>ACCOUNT · ORDERS</SectionLabel>
    <h1>我的订单</h1>
    <p className="orders-lead">查看当前账户下的演示订单记录，订单不产生真实付款或发货。{hasPermission("orders.manage") && <> · <Link to="/admin/orders">管理全部订单 ↗</Link></>}</p>
    {!isAuthenticated && <div className="empty-state orders-guest">登录后可查看订单记录。<Link to="/account">去登录 ↗</Link></div>}
    <OrderHistory showHeading={false} />
  </main></Layout>;
}
