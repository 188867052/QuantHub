import { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../app-context";
import { Layout, SectionLabel } from "../site-layout";

/** SSO 回跳落地页：从 URL fragment 读取本站 token（fragment 不会发到服务器），写入登录态后跳转。 */
export default function SsoCallbackPage() {
  const { signIn } = useAuth();
  const navigate = useNavigate();
  const [message, setMessage] = useState("正在完成单点登录…");
  const handled = useRef(false);

  useEffect(() => {
    if (handled.current) return;
    handled.current = true;
    try {
      const hash = new URLSearchParams(window.location.hash.replace(/^#/, ""));
      const accessToken = hash.get("accessToken");
      const email = hash.get("email");
      const next = hash.get("next");
      if (!accessToken || !email) {
        setMessage("单点登录信息不完整，请重新登录。");
        return;
      }
      signIn(accessToken, email);
      window.history.replaceState(null, "", next && next.startsWith("/") && !next.startsWith("//") ? next : "/account");
      navigate(window.location.pathname, { replace: true });
    } catch {
      setMessage("单点登录失败，请重新登录。");
    }
  }, []);

  return <Layout>
    <main className="page-shell">
      <SectionLabel>SSO · 单点登录</SectionLabel>
      <h1>{message}</h1>
    </main>
  </Layout>;
}
