import { useQuery } from "@tanstack/react-query";
import { apiRequest } from "../api";

/**
 * 会员中心「我的账户」用：拉取当前登录邮箱提交的 Token 申请及审批状态。
 * queryKey 带上 email，切换账号不会串数据；未登录时不发起请求。
 */
export function useMyTrialRequests(email: string | null, enabled: boolean) {
  return useQuery({
    queryKey: ["my-trial-requests", email],
    queryFn: () => apiRequest("/trial-requests/mine"),
    enabled: enabled && !!email,
    retry: false,
    refetchOnWindowFocus: false
  });
}
