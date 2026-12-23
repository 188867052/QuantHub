import type { ReactNode } from "react";
import { redirectToSsoLogin } from "../lib/sso-login";

/** 登录入口按钮：点击后直接跳转 SSO 站点，不经过本站 /login 页面。 */
export function SsoLoginLink({ next, className, children, onClick, ariaLabel }: {
  next?: string | null;
  className?: string;
  children: ReactNode;
  onClick?: () => void;
  ariaLabel?: string;
}) {
  return <button type="button" className={className} aria-label={ariaLabel} onClick={() => {
    onClick?.();
    void redirectToSsoLogin(next);
  }}>{children}</button>;
}
