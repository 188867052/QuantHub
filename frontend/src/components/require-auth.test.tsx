import { render, screen } from "@testing-library/react";
import { MemoryRouter, Route, Routes, useLocation } from "react-router-dom";
import { describe, expect, it } from "vitest";
import { AuthContext } from "../app-context";
import RequireAuth from "./require-auth";

function LocationProbe() {
  const location = useLocation();
  return <div data-testid="location">{`${location.pathname}${location.search}`}</div>;
}

function renderRoute(path: string, isAuthenticated: boolean) {
  return render(
    <AuthContext.Provider value={{ isAuthenticated } as any}>
      <MemoryRouter initialEntries={[path]}>
        <Routes>
          <Route path="/login" element={<div>登录页</div>} />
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
  it("未登录访问管理页时跳转登录页，并带上原地址", async () => {
    renderRoute("/admin/sync", false);

    expect(await screen.findByText("登录页")).toBeInTheDocument();
    expect(screen.queryByText("数据同步管理")).not.toBeInTheDocument();
    expect(screen.getByTestId("location")).toHaveTextContent("/login?next=%2Fadmin%2Fsync");
  });

  it("未登录时保留原地址的查询参数", async () => {
    renderRoute("/admin/sync?job=tushare.daily", false);

    expect(await screen.findByText("登录页")).toBeInTheDocument();
    expect(screen.getByTestId("location")).toHaveTextContent("/login?next=%2Fadmin%2Fsync%3Fjob%3Dtushare.daily");
  });

  it("已登录时正常渲染受保护页面", () => {
    renderRoute("/admin/sync", true);

    expect(screen.getByText("数据同步管理")).toBeInTheDocument();
    expect(screen.getByTestId("location")).toHaveTextContent("/admin/sync");
  });
});
