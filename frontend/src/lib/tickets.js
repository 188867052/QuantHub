// 工单类型与状态文案：前台「我的工单」和后台工单管理共用一份，避免两边改文案时漏改。

export const TICKET_TYPES = [
  ["CustomData", "定制数据"],
  ["Support", "客服咨询"]
];

export const TICKET_STATUSES = [
  ["Submitted", "待处理"],
  ["InProgress", "处理中"],
  ["Resolved", "已解决"],
  ["Closed", "已关闭"]
];

export const TICKET_TYPE_LABELS = Object.fromEntries(TICKET_TYPES);
export const TICKET_STATUS_LABELS = Object.fromEntries(TICKET_STATUSES);
