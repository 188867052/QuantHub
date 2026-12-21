import { createContext, useContext } from "react";

// 购买功能总开关：默认开启，避免接口返回前购买入口闪烁消失。
// 值来自系统变量 Purchase.Enabled，由 /api/site-settings/purchase-enabled 公开读取。
export const PurchaseContext = createContext({ purchaseEnabled: true });

export function usePurchase() {
  return useContext(PurchaseContext);
}
