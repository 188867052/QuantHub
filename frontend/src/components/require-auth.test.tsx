import { render, screen } from "@testing-library/react";
import { MemoryRouter, Route, Routes, useLocation } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { AuthContext } from "../app-context";
import { redirectToSsoLogin } from "../lib/sso-login";
import RequireAuth from "./require-auth";

vi.mock("../lib/sso-login", () => ({ redirectToSsoLogin: vi.fn() }));

function LocationProbe() {
  const location = useLocation();
  return <div data-testid="location">{`${location.pathname}${location.search}`}</div>;
}

function renderRoute(path: string, isAuthenticated: boolean, signingOut = false) {
  return render(
    <AuthContext.Provider value={{ isAuthenticated, signingOut } as any}>
      <MemoryRouter initialEntries={[path]}>
        <Routes>
          <Route element={<RequireAuth />}>
            <Route path="/admin/sync" element={<div>数据同步管理</div>} />
          </Route>
        </Routes>
        <LocationProbe />
      </MemoryRouter>
    </AuthContext.Provider>
  );
}

describe("RequireAuth", () => {
  beforeEach(() => vi.clearAllMocks());

  it("未登录访问管理页时直接跳转 SSO，并带上原地址", () => {
    renderRoute("/admin/sync", false);

    expect(redirectToSsoLogin).toHaveBeenCalledWith("/admin/sync");
    expect(screen.queryByText("数据同步管理")).not.toBeInTheDocument();
    expect(screen.getByTestId("location")).toHaveTextContent("/admin/sync");
  });

  it("未登录时保留原地址的查询参数传给 SSO", () => {
    renderRoute("/admin/sync?job=tushare.daily", false);

    expect(redirectToSsoLogin).toHaveBeenCalledWith("/admin/sync?job=tushare.daily");
    expect(screen.queryByText("数据同步管理")).not.toBeInTheDocument();
  });

  it("已登录时正常渲染受保护页面且不触发 SSO 跳转", () => {
    renderRoute("/admin/sync", true);

    expect(screen.getByText("数据同步管理")).toBeInTheDocument();
    expect(screen.getByTestId("location")).toHaveTextContent("/admin/sync");
    expect(redirectToSsoLogin).not.toHaveBeenCalled();
  });

  it("全局登出过程中不抢先跳转 SSO 登录页，避免中止 /logout", () => {
    renderRoute("/admin/sync", false, true);

    expect(redirectToSsoLogin).not.toHaveBeenCalled();
    expect(screen.getByText(/正在退出所有系统/)).toBeInTheDocument();
    expect(screen.queryByText("数据同步管理")).not.toBeInTheDocument();
  });
});
