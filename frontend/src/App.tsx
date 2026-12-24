import { lazy, Suspense, useContext, useEffect, useMemo, useRef, useState } from "react";
import { Link, Navigate, Route, Routes, useLocation } from "react-router-dom";
import { AuthContext, ThemeContext } from "./app-context";
import { PurchaseContext } from "./purchase-context";
import { TicketType } from "./lib/enums";
const AdminLayout = lazy(() => import("./admin-layout"));
const MemberLayout = lazy(() => import("./member-layout"));

// 所有页面按路由拆分，避免页面代码进入入口包。
const HomePage = lazy(() => import("./pages/HomePage"));
const SsoCallbackPage = lazy(() => import("./pages/SsoCallbackPage"));
const AccountPage = lazy(() => import("./pages/AccountPage"));
const CatalogPage = lazy(() => import("./pages/CatalogPages").then((module) => ({ default: module.CatalogPage })));
const DatasetPage = lazy(() => import("./pages/CatalogPages").then((module) => ({ default: module.DatasetPage })));
const AdminOverviewPage = lazy(() => import("./pages/AdminOverviewPage"));
const AdminRolesPage = lazy(() => import("./pages/AdminRolesPage"));
const AdminUsersPage = lazy(() => import("./pages/AdminUsersPage"));
const AdminTicketsPage = lazy(() => import("./pages/AdminTicketsPage"));
const AdminOrdersPage = lazy(() => import("./pages/AdminOrdersPage"));
const AdminLogsPage = lazy(() => import("./pages/AdminLogsPage"));
const AdminPerformancePage = lazy(() => import("./pages/AdminPerformancePage"));
const AdminDataApiUsagePage = lazy(() => import("./pages/AdminDataApiUsagePage"));
const AdminLoginRecordsPage = lazy(() => import("./pages/AdminLoginRecordsPage"));
const AdminSystemPage = lazy(() => import("./pages/AdminSystemPage"));
const AdminSyncPage = lazy(() => import("./pages/AdminSyncPage"));
const AdminVariablesPage = lazy(() => import("./pages/AdminVariablesPage"));
const AdminTokensPage = lazy(() => import("./pages/AdminTokensPage"));
const AdminClientTokensPage = lazy(() => import("./pages/AdminClientTokensPage"));
const AdminApiTestsPage = lazy(() => import("./pages/AdminApiTestsPage"));
const AdminDataMonitorPage = lazy(() => import("./pages/AdminDataMonitorPage"));
const AdminDataMonitorDetailPage = lazy(() => import("./pages/AdminDataMonitorDetailPage"));
const AdminReleasesPage = lazy(() => import("./pages/AdminReleasesPage"));
const AdminNetdiskPage = lazy(() => import("./pages/AdminNetdiskPage"));
const AdminProductsPage = lazy(() => import("./pages/AdminProductsPage"));
const AdminDatabasePage = lazy(() => import("./pages/AdminDatabasePage"));
const DocsPage = lazy(() => import("./pages/DocsPage"));
const TrialApplyPage = lazy(() => import("./pages/TrialApplyPage"));
const LearnPage = lazy(() => import("./pages/InfoPages").then((module) => ({ default: module.LearnPage })));
const CheckoutPage = lazy(() => import("./pages/CheckoutPage"));
const OrdersPage = lazy(() => import("./pages/OrdersPage"));
const MyTicketsPage = lazy(() => import("./pages/MyTicketsPage"));
const PricingPage = lazy(() => import("./pages/PricingPage"));
const SupportPage = lazy(() => import("./pages/SupportPage"));
import { Layout, SectionLabel } from "./site-layout";
import { apiRequest } from "./api";
import PasswordDialog from "./components/password-dialog";
import RequireAuth from "./components/require-auth";
import SsoLogoutPage from "./pages/SsoLogoutPage";
import { buildLogoutReturnUrl, redirectToSsoLogin } from "./lib/sso-login";

function getEmailFromToken(token) {
  if (!token) return "";
  try {
    const encodedPayload = token.split(".")[1].replace(/-/g, "+").replace(/_/g, "/");
    const payload = JSON.parse(atob(encodedPayload));
    return payload.email ?? payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"] ?? "";
  } catch {
    return "";
  }
}

const EMPTY_AUTH = { isAuthenticated: false, accountEmail: "", roles: [], permissions: [], profileLoaded: true };

// 权限来自异步的 /auth/me。刷新管理后台时若等接口返回再渲染侧边栏，
// 首屏会短暂只剩一行“无权限”文字，看起来像样式没加载。
// 把上次的权限缓存下来，刷新时用缓存立即渲染，接口返回后再校准。
function readCachedProfile() {
  try {
    const roles = JSON.parse(localStorage.getItem("qf_roles") || "[]");
    const permissions = JSON.parse(localStorage.getItem("qf_permissions") || "[]");
    return {
      roles: Array.isArray(roles) ? roles : [],
      permissions: Array.isArray(permissions) ? permissions : []
    };
  } catch {
    return { roles: [], permissions: [] };
  }
}

function clearCachedProfile() {
  try {
    localStorage.removeItem("qf_roles");
    localStorage.removeItem("qf_permissions");
  } catch {
    // 存储不可用时忽略，权限仍只保留在内存中。
  }
}

function NotFoundPage() {
  return <Layout><main className="page-shell not-found"><SectionLabel>404 · 页面不存在</SectionLabel><h1>这条路径没有数据。</h1><Link className="button button-lime" to="/">返回首页</Link></main></Layout>;
}

/** 兼容旧书签与 SSO 退出回跳：/login 不再展示本站登录表单，直接转跳 SSO。 */
function SsoLoginRedirect() {
  const location = useLocation();
  useEffect(() => {
    const next = new URLSearchParams(location.search).get("next");
    void redirectToSsoLogin(next);
  }, [location.search]);
  return <Layout><main className="page-shell"><SectionLabel>SSO · 单点登录</SectionLabel><h1>正在跳转到统一身份认证…</h1></main></Layout>;
}

// 购买功能关闭时，隐藏相关入口并阻止直接访问对应路由。
function PurchaseRoute({ children }) {
  const { purchaseEnabled } = useContext(PurchaseContext);
  return purchaseEnabled ? children : <Navigate to="/" replace />;
}

export default function App() {
  const [purchaseEnabled, setPurchaseEnabled] = useState(true);
  const [theme, setTheme] = useState(() => document.documentElement.dataset.theme === "light" ? "light" : "dark");
  const [auth, setAuth] = useState(() => {
    const token = localStorage.getItem("qf_token");
    const cached = readCachedProfile();
    return {
      isAuthenticated: Boolean(token),
      accountEmail: localStorage.getItem("qf_email") || getEmailFromToken(token),
      roles: cached.roles,
      permissions: cached.permissions,
      profileLoaded: false
    };
  });
  const signingOutRef = useRef(false);
  const [signingOut, setSigningOut] = useState(false);
  const toggleTheme = () => setTheme((current) => current === "dark" ? "light" : "dark");

  const signIn = (token, email) => {
    localStorage.setItem("qf_token", token);
    localStorage.setItem("qf_email", email);
    clearCachedProfile();
    setAuth({ isAuthenticated: true, accountEmail: email, roles: [], permissions: [], profileLoaded: false });
  };
  const clearSession = () => {
    localStorage.removeItem("qf_token");
    localStorage.removeItem("qf_email");
    clearCachedProfile();
    setAuth(EMPTY_AUTH);
  };
  // 退出走 SSO：撤销全局会话并通知其他接入系统，不能只清本站 token。
  // 关键顺序：先拿到 SSO /logout 地址，再清本地态并跳转；否则 RequireAuth 会抢先跳到
  // SSO /login?clientId=quant... 中断 /logout 导航，导致 SSO 会话未撤销、仍显示二次确认页。
  const signOut = async () => {
    if (signingOutRef.current) return;
    signingOutRef.current = true;
    setSigningOut(true);
    try {
      const config = await apiRequest("/auth/sso/config");
      clearSession();
      if (!config.enabled || !config.logoutUrl) {
        window.location.assign("/");
        return;
      }
      // QH-36: 退出后直接回到 SSO 登录页并携带 quant 的 clientId/redirectUri，
      // 重新登录直接跳回 QuantHub，不经过「选择要进入的系统」页面。
      const state = Math.random().toString(36).slice(2);
      try {
        sessionStorage.setItem("qf_sso_state", state);
      } catch {
        // 隐私模式下忽略。
      }
      const returnUrl = buildLogoutReturnUrl(config.loginUrl ?? "", state, "/");
      window.location.assign(`${config.logoutUrl}?returnUrl=${encodeURIComponent(returnUrl)}`);
    } catch {
      clearSession();
      window.location.assign("/");
    }
  };

  useEffect(() => {
    const handleUnauthorized = () => { if (!signingOutRef.current) clearSession(); };
    // SSO 退出页通过 iframe 清了本站 localStorage，其他已打开的标签页同步退出。
    const handleStorage = (event) => {
      if (event.key === "qf_token" && !event.newValue && localStorage.getItem("qf_token")) clearSession();
    };
    window.addEventListener("qf:unauthorized", handleUnauthorized);
    window.addEventListener("storage", handleStorage);
    return () => {
      window.removeEventListener("qf:unauthorized", handleUnauthorized);
      window.removeEventListener("storage", handleStorage);
    };
  }, []);

  useEffect(() => {
    if (!auth.isAuthenticated) return undefined;
    let active = true;
    apiRequest("/auth/me").then((profile) => {
      if (!active) return;
      try {
        localStorage.setItem("qf_roles", JSON.stringify(profile.roles));
        localStorage.setItem("qf_permissions", JSON.stringify(profile.permissions));
      } catch {
        // 存储不可用时忽略，权限仍保留在内存中。
      }
      setAuth((current) => ({
        ...current,
        accountEmail: profile.email,
        roles: profile.roles,
        permissions: profile.permissions,
        profileLoaded: true
      }));
    }).catch((error) => {
      if (!active) return;
      if (error.status === 401) {
        clearSession();
      } else {
        // 接口异常时也要结束加载态，避免管理后台一直停在缓存权限上。
        setAuth((current) => ({ ...current, profileLoaded: true }));
      }
    });
    return () => { active = false; };
  }, [auth.isAuthenticated]);

  useEffect(() => {
    let active = true;
    apiRequest("/site-settings/purchase-enabled")
      .then((result) => { if (active) setPurchaseEnabled(Boolean(result?.enabled)); })
      .catch(() => { if (active) setPurchaseEnabled(true); });
    return () => { active = false; };
  }, []);

  useEffect(() => {
    document.documentElement.dataset.theme = theme;
    document.querySelector('meta[name="theme-color"]')?.setAttribute("content", theme === "dark" ? "#111512" : "#ffffff");
    try {
      localStorage.setItem("qf-theme", theme);
    } catch {
      // The selected theme remains active for this page even if storage is unavailable.
    }
  }, [theme]);

  const authValue = useMemo(() => ({
    ...auth,
    signingOut,
    signIn,
    signOut,
    // 刷新时用缓存权限先渲染完整布局；若缓存为空且仍在加载，
    // 乐观放行已登录用户，避免侧边栏和卡片在接口返回前集体消失。
    hasPermission: (permission) => {
      if (!auth.isAuthenticated) return false;
      if (auth.profileLoaded || auth.permissions.length > 0) {
        return auth.permissions.includes(permission);
      }
      return true;
    }
  }), [auth, signingOut]);
  const themeValue = useMemo(() => ({ theme, toggleTheme }), [theme]);

  const purchaseValue = useMemo(() => ({ purchaseEnabled }), [purchaseEnabled]);

  return <AuthContext.Provider value={authValue}>
    <ThemeContext.Provider value={themeValue}>
      <PurchaseContext.Provider value={purchaseValue}>
      <Suspense fallback={<div className="page-shell route-loading">页面加载中…</div>}>
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/catalog" element={<CatalogPage />} />
        <Route path="/catalog/:slug" element={<DatasetPage />} />
        <Route path="/docs" element={<DocsPage />} />
        <Route path="/trial" element={<TrialApplyPage />} />
        <Route path="/learn" element={<LearnPage />} />
        <Route path="/pricing" element={<PurchaseRoute><PricingPage /></PurchaseRoute>} />
        <Route path="/checkout" element={<PurchaseRoute><CheckoutPage /></PurchaseRoute>} />
        <Route path="/login" element={<SsoLoginRedirect />} />
        <Route path="/sso/callback" element={<SsoCallbackPage />} />
        <Route path="/sso/logout" element={<SsoLogoutPage />} />
        <Route element={<RequireAuth />}>
          <Route element={<MemberLayout />}>
            <Route path="/orders" element={<PurchaseRoute><OrdersPage /></PurchaseRoute>} />
            <Route path="/my-tickets" element={<MyTicketsPage />} />
            <Route path="/account" element={<AccountPage />} />
          </Route>
          <Route path="/admin" element={<AdminLayout />}>
            <Route index element={<AdminOverviewPage />} />
            <Route path="roles" element={<AdminRolesPage />} />
            <Route path="users" element={<AdminUsersPage />} />
            <Route path="tickets" element={<AdminTicketsPage />} />
            <Route path="orders" element={<PurchaseRoute><AdminOrdersPage /></PurchaseRoute>} />
            <Route path="logs" element={<AdminLogsPage />} />
            <Route path="performance" element={<AdminPerformancePage />} />
            <Route path="data-api-usage" element={<AdminDataApiUsagePage />} />
            <Route path="logins" element={<AdminLoginRecordsPage />} />
            <Route path="system" element={<AdminSystemPage />} />
            <Route path="database" element={<AdminDatabasePage />} />
            <Route path="sync" element={<AdminSyncPage />} />
            <Route path="data-monitor" element={<AdminDataMonitorPage />} />
            <Route path="data-monitor/:datasetKey" element={<AdminDataMonitorDetailPage />} />
            <Route path="variables" element={<AdminVariablesPage />} />
            <Route path="tokens" element={<AdminTokensPage />} />
            <Route path="client-tokens" element={<AdminClientTokensPage />} />
            <Route path="api-tests" element={<AdminApiTestsPage />} />
            <Route path="releases" element={<AdminReleasesPage />} />
            <Route path="netdisk" element={<AdminNetdiskPage />} />
            <Route path="prices" element={<PurchaseRoute><AdminProductsPage /></PurchaseRoute>} />
            <Route path="products" element={<PurchaseRoute><AdminProductsPage /></PurchaseRoute>} />
          </Route>
        </Route>
        <Route path="/custom-data" element={<SupportPage type={TicketType.CustomData} />} />
        <Route path="/support" element={<SupportPage type={TicketType.Support} />} />
        <Route path="*" element={<NotFoundPage />} />
      </Routes>
      </Suspense>
      <PasswordDialog />
      </PurchaseContext.Provider>
    </ThemeContext.Provider>
  </AuthContext.Provider>;
}
