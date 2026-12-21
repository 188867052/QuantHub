import { useEffect, useRef } from "react";
import { Layout, SectionLabel } from "../site-layout";

/** Loaded by the SSO logout page in an iframe: clear local session only, never redirect the top frame. */
export default function SsoLogoutPage() {
  const handled = useRef(false);

  useEffect(() => {
    if (handled.current) return;
    handled.current = true;
    localStorage.removeItem("qf_token");
    localStorage.removeItem("qf_email");
    localStorage.removeItem("qf_roles");
    localStorage.removeItem("qf_permissions");
    window.dispatchEvent(new Event("qf:unauthorized"));
  }, []);

  return <Layout>
    <main className="page-shell">
      <SectionLabel>SSO · 单点登出</SectionLabel>
      <h1>已退出登录</h1>
    </main>
  </Layout>;
}
