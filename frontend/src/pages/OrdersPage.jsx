import { Layout, SectionLabel } from "../site-layout.jsx";
import OrderHistory from "../components/order-history.jsx";

export default function OrdersPage() {
  return <Layout><main className="page-shell orders-page">
    <SectionLabel>ACCOUNT · ORDERS</SectionLabel>
    <h1>我的订单</h1>
    <p className="orders-lead">查看当前账户下的演示订单记录，订单不产生真实付款或发货。</p>
    <OrderHistory />
  </main></Layout>;
}
