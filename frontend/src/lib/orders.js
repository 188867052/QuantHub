// 订单状态与商品类型的展示文案：会员中心与后台订单页共用同一套映射。
import { OrderStatus, OfferKind } from "./enums.js";

export const ORDER_STATUS_LABELS = {
  [OrderStatus.Confirmed]: "已确认",
  [OrderStatus.Submitted]: "待确认",
  [OrderStatus.Cancelled]: "已取消",
  [OrderStatus.Refunded]: "已退款"
};

export const orderStatusLabel = (status) => ORDER_STATUS_LABELS[status] ?? status;

// 会员端订单都是演示订单，确认状态额外标注「演示」，与后台文案区分。
export const memberOrderStatusLabel = (status) => (status === OrderStatus.Confirmed ? "已确认（演示）" : orderStatusLabel(status));

export const orderStatusClass = (status) => `order-status order-status-${(status || "unknown").toLowerCase()}`;

// 商品类型：订单明细与「我的数据」共用。
export const orderKindLabel = (kind) => ({ [OfferKind.Package]: "套餐", [OfferKind.Item]: "单品", [OfferKind.Dataset]: "数据" }[kind] ?? kind);

// 定价页与结算页的方案类型。
export const planKindLabel = (kind) => (kind === OfferKind.Package ? "年度方案" : "单项数据");
