import { useEffect } from "react";
import { Outlet, useLocation } from "react-router-dom";
import { useAuth } from "../app-context";
import { redirectToSsoLogin } from "../lib/sso-login";

/**
 * 受保护路由的登录守卫：未登录时直接跳转 SSO 单点登录站点，并携带当前地址，
 * 登录成功后由 SSO 回调把 next 带回本站。
 */
export default function RequireAuth() {
  const { isAuthenticated } = useAuth();
  const location = useLocation();

  useEffect(() => {
    if (isAuthenticated) return;
    const next = `${location.pathname}${location.search}${location.hash}`;
    void redirectToSsoLogin(next);
  }, [isAuthenticated, location.pathname, location.search, location.hash]);

  if (!isAuthenticated) return <div className="page-shell route-loading">正在跳转到统一身份认证…</div>;

  return <Outlet />;
}
