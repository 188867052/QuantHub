import { Link } from "react-router-dom";
import { SectionLabel } from "../site-layout";
import { useAuth } from "../app-context";
import OrderHistory from "../components/order-history";
import { SsoLoginLink } from "../components/sso-login-link";

export default function OrdersPage() {
  const { isAuthenticated, hasPermission } = useAuth();
  return <main className="member-page orders-page">
    <SectionLabel>MEMBER CENTER · ORDERS</SectionLabel>
    <h1>我的订单</h1>
    <p className="orders-lead">查看当前账户下的演示订单记录，订单不产生真实付款或发货。{hasPermission("orders.manage") && <> · <Link to="/admin/orders">管理全部订单 ↗</Link></>}</p>
    {!isAuthenticated && <div className="empty-state orders-guest">登录后可查看订单记录。<SsoLoginLink className="sso-link-button" next="/orders">去登录 ↗</SsoLoginLink></div>}
    <OrderHistory showHeading={false} />
  </main>;
}
