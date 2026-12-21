import { useQuery } from "@tanstack/react-query";
import { apiRequest } from "../api";

/**
 * 会员中心「我的工单」用：拉取当前登录账户提交的工单。
 * queryKey 带上 email，切换账号不会串数据；未登录时不发起请求。
 */
export function useMyTickets(email: string | null, enabled: boolean) {
  return useQuery({
    queryKey: ["my-tickets", email],
    queryFn: () => apiRequest("/support-tickets/mine"),
    enabled: enabled && !!email,
    retry: false,
    refetchOnWindowFocus: false
  });
}
