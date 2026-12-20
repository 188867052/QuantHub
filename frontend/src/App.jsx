import { lazy, Suspense, useEffect, useMemo, useState } from "react";
import { Link, Route, Routes } from "react-router-dom";
import { AuthContext, ThemeContext } from "./app-context.jsx";
import LoginPage from "./pages/LoginPage.jsx";
import HomePage from "./pages/HomePage.jsx";
import AdminLayout from "./admin-layout.jsx";
import MemberLayout from "./member-layout.jsx";

// 首屏只加载首页、登录页和布局；其余页面按路由拆分，避免单个 500KB 的入口包。
const AccountPage = lazy(() => import("./pages/AccountPage.jsx"));
const CatalogPage = lazy(() => import("./pages/CatalogPages.jsx").then((module) => ({ default: module.CatalogPage })));
const DatasetPage = lazy(() => import("./pages/CatalogPages.jsx").then((module) => ({ default: module.DatasetPage })));
const AdminOverviewPage = lazy(() => import("./pages/AdminOverviewPage.jsx"));
const AdminRolesPage = lazy(() => import("./pages/AdminRolesPage.jsx"));
const AdminUsersPage = lazy(() => import("./pages/AdminUsersPage.jsx"));
const AdminTicketsPage = lazy(() => import("./pages/AdminTicketsPage.jsx"));
const AdminOrdersPage = lazy(() => import("./pages/AdminOrdersPage.jsx"));
const AdminLogsPage = lazy(() => import("./pages/AdminLogsPage.jsx"));
const AdminPerformancePage = lazy(() => import("./pages/AdminPerformancePage.jsx"));
const AdminDataApiUsagePage = lazy(() => import("./pages/AdminDataApiUsagePage.jsx"));
const AdminLoginRecordsPage = lazy(() => import("./pages/AdminLoginRecordsPage.jsx"));
const AdminSystemPage = lazy(() => import("./pages/AdminSystemPage.jsx"));
const AdminSyncPage = lazy(() => import("./pages/AdminSyncPage.jsx"));
const AdminVariablesPage = lazy(() => import("./pages/AdminVariablesPage.jsx"));
const AdminTokensPage = lazy(() => import("./pages/AdminTokensPage.jsx"));
const AdminApiTestsPage = lazy(() => import("./pages/AdminApiTestsPage.jsx"));
const AdminDataMonitorPage = lazy(() => import("./pages/AdminDataMonitorPage.jsx"));
const AdminDataMonitorDetailPage = lazy(() => import("./pages/AdminDataMonitorDetailPage.jsx"));
const AdminReleasesPage = lazy(() => import("./pages/AdminReleasesPage.jsx"));
const AdminNetdiskPage = lazy(() => import("./pages/AdminNetdiskPage.jsx"));
const AdminProductsPage = lazy(() => import("./pages/AdminProductsPage.jsx"));
const AdminDatabasePage = lazy(() => import("./pages/AdminDatabasePage.jsx"));
const DocsPage = lazy(() => import("./pages/DocsPage.jsx"));
const LearnPage = lazy(() => import("./pages/InfoPages.jsx").then((module) => ({ default: module.LearnPage })));
const CheckoutPage = lazy(() => import("./pages/CheckoutPage.jsx"));
const OrdersPage = lazy(() => import("./pages/OrdersPage.jsx"));
const MyDataPage = lazy(() => import("./pages/MyDataPage.jsx"));
const PricingPage = lazy(() => import("./pages/PricingPage.jsx"));
const SupportPage = lazy(() => import("./pages/SupportPage.jsx"));
import { Layout, SectionLabel } from "./site-layout.jsx";
import { apiRequest } from "./api.js";
import PasswordDialog from "./components/password-dialog.jsx";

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

export default function App() {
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
  const toggleTheme = () => setTheme((current) => current === "dark" ? "light" : "dark");

  const signIn = (token, email) => {
    localStorage.setItem("qf_token", token);
    localStorage.setItem("qf_email", email);
    clearCachedProfile();
    setAuth({ isAuthenticated: true, accountEmail: email, roles: [], permissions: [], profileLoaded: false });
  };
  const signOut = () => {
    localStorage.removeItem("qf_token");
    localStorage.removeItem("qf_email");
    clearCachedProfile();
    setAuth({ isAuthenticated: false, accountEmail: "", roles: [], permissions: [], profileLoaded: true });
  };

  useEffect(() => {
    const handleUnauthorized = () => signOut();
    window.addEventListener("qf:unauthorized", handleUnauthorized);
    return () => window.removeEventListener("qf:unauthorized", handleUnauthorized);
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
        localStorage.removeItem("qf_token");
        localStorage.removeItem("qf_email");
        clearCachedProfile();
        setAuth({ isAuthenticated: false, accountEmail: "", roles: [], permissions: [], profileLoaded: true });
      } else {
        // 接口异常时也要结束加载态，避免管理后台一直停在缓存权限上。
        setAuth((current) => ({ ...current, profileLoaded: true }));
      }
    });
    return () => { active = false; };
  }, [auth.isAuthenticated]);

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
  }), [auth]);
  const themeValue = useMemo(() => ({ theme, toggleTheme }), [theme]);

  return <AuthContext.Provider value={authValue}>
    <ThemeContext.Provider value={themeValue}>
      <Suspense fallback={<div className="page-shell route-loading">页面加载中…</div>}>
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/catalog" element={<CatalogPage />} />
        <Route path="/catalog/:slug" element={<DatasetPage />} />
        <Route path="/docs" element={<DocsPage />} />
        <Route path="/learn" element={<LearnPage />} />
        <Route path="/pricing" element={<PricingPage />} />
        <Route path="/checkout" element={<CheckoutPage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route element={<MemberLayout />}>
          <Route path="/orders" element={<OrdersPage />} />
          <Route path="/my-data" element={<MyDataPage />} />
          <Route path="/account" element={<AccountPage />} />
        </Route>
        <Route path="/admin" element={<AdminLayout />}>
          <Route index element={<AdminOverviewPage />} />
          <Route path="roles" element={<AdminRolesPage />} />
          <Route path="users" element={<AdminUsersPage />} />
          <Route path="tickets" element={<AdminTicketsPage />} />
          <Route path="orders" element={<AdminOrdersPage />} />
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
          <Route path="api-tests" element={<AdminApiTestsPage />} />
          <Route path="releases" element={<AdminReleasesPage />} />
          <Route path="netdisk" element={<AdminNetdiskPage />} />
          <Route path="prices" element={<AdminProductsPage />} />
          <Route path="products" element={<AdminProductsPage />} />
        </Route>
        <Route path="/custom-data" element={<SupportPage type="CustomData" />} />
        <Route path="/support" element={<SupportPage type="Support" />} />
        <Route path="*" element={<NotFoundPage />} />
      </Routes>
      </Suspense>
      <PasswordDialog />
    </ThemeContext.Provider>
  </AuthContext.Provider>;
}
