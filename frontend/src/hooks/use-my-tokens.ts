import { useQuery } from "@tanstack/react-query";
import { apiRequest } from "../api";

/**
 * 会员中心「我的账户」用：拉取当前登录邮箱名下的 API token。
 * queryKey 带上 email，切换账号不会串数据；未登录时不发起请求。
 */
export function useMyTokens(email: string | null, enabled: boolean) {
  return useQuery({
    queryKey: ["my-tokens", email],
    queryFn: () => apiRequest("/my-tokens"),
    enabled: enabled && !!email,
    retry: false,
    refetchOnWindowFocus: false
  });
}
