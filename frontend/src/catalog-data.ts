export const markets = ["全部市场", "A 股", "指数"];

export const fieldTypes = {
  tradeDate: "date", symbol: "string", time: "time", price: "decimal",
  volume: "int64", side: "string", open: "decimal", high: "decimal",
  low: "decimal", close: "decimal", amount: "decimal"
};

export const fieldDescriptions = {
  tradeDate: "交易日期", symbol: "证券代码", time: "成交时间",
  price: "成交价格", volume: "成交量", side: "买卖方向",
  open: "开盘价", high: "最高价", low: "最低价", close: "收盘价",
  amount: "成交额"
};

const integerFormatter = new Intl.NumberFormat("zh-CN");
export const formatNumber = (value) => integerFormatter.format(value ?? 0);
