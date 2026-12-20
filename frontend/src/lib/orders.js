// 订单状态与商品类型的展示文案：会员中心与后台订单页共用同一套映射。

export const ORDER_STATUS_LABELS = {
  Confirmed: "已确认",
  Submitted: "待确认",
  Cancelled: "已取消",
  Refunded: "已退款"
};

export const orderStatusLabel = (status) => ORDER_STATUS_LABELS[status] ?? status;

// 会员端订单都是演示订单，确认状态额外标注「演示」，与后台文案区分。
export const memberOrderStatusLabel = (status) => (status === "Confirmed" ? "已确认（演示）" : orderStatusLabel(status));

export const orderStatusClass = (status) => `order-status order-status-${(status || "unknown").toLowerCase()}`;

// 商品类型：订单明细与「我的数据」共用。
export const orderKindLabel = (kind) => ({ Package: "套餐", Item: "单品", Dataset: "数据" }[kind] ?? kind);

// 定价页与结算页的方案类型。
export const planKindLabel = (kind) => (kind === "Package" ? "年度方案" : "单项数据");
