import { apiRequest } from "../api";

/** QUANT 项目登录统一走 SSO 站点，本站不再提供独立的账号密码登录页。 */
// 未取到后端下发的 SSO 登录地址时的兜底：优先 VITE_SSO_BASE_URL，否则按当前页面的协议与主机名推导（SSO 同机部署在 8483 端口）。
// 不再写死公网 IP，换域名/上线新主机无需改代码。
function resolveSsoBase(): string {
  const configured = (import.meta.env.VITE_SSO_BASE_URL ?? "").trim().replace(/\/+$/, "");
  if (configured) return configured;
  if (typeof window === "undefined" || !window.location?.hostname) return "";
  return `${window.location.protocol}//${window.location.hostname}:8483`;
}

const SSO_STATE_KEY = "qf_sso_state";

/** 只允许站内绝对路径，避免 next=//evil.com 造成开放重定向。 */
export function safeNextPath(next?: string | null): string {
  return next && next.startsWith("/") && !next.startsWith("//") ? next : "/";
}

/** 在后端下发的 SSO 登录地址上补齐 state 与回跳地址。 */
export function buildSsoLoginUrl(loginUrl: string, next?: string | null, state?: string): string {
  const fallback = `${resolveSsoBase()}/login?clientId=quant&redirectUri=${encodeURIComponent(`${window.location.origin}/api/auth/sso/callback`)}`;
  const url = new URL(loginUrl || fallback, window.location.origin);
  url.searchParams.set("state", state ?? Math.random().toString(36).slice(2));
  url.searchParams.set("next", safeNextPath(next));
  return url.toString();
}

/**
 * QH-36: 退出后的落点直接指向 SSO 登录页（站内相对路径，SSO 登出页 safeReturnUrl 接受），
 * 带上 clientId=quant / redirectUri / state / next，重新登录后由票据直接回跳 QuantHub，
 * 不再出现「选择要进入的系统」页面。
 */
export function buildLogoutReturnUrl(loginUrl: string, state: string, next?: string | null): string {
  const full = buildSsoLoginUrl(loginUrl, next, state);
  try {
    const url = new URL(full, window.location.origin);
    return `${url.pathname}${url.search}`;
  } catch {
    return full;
  }
}

/** 点击登录 / 未登录访问受保护资源时，直接跳转 SSO 单点登录站点。 */
export async function redirectToSsoLogin(next?: string | null): Promise<void> {
  let loginUrl = "";
  try {
    const config = await apiRequest("/auth/sso/config");
    loginUrl = config?.loginUrl ?? "";
  } catch {
    // 配置读取失败时仍回退到 SSO 站点，避免退回已下线的本站登录页。
  }
  const state = Math.random().toString(36).slice(2);
  try {
    sessionStorage.setItem(SSO_STATE_KEY, state);
  } catch {
    // 存储不可用时不影响跳转。
  }
  window.location.assign(buildSsoLoginUrl(loginUrl, next, state));
}
