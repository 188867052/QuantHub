import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import AdminSyncPage from "./AdminSyncPage";

vi.mock("../api", async (importOriginal) => {
  const actual = await importOriginal<typeof import("../api")>();
  return { ...actual, apiRequest: vi.fn() };
});
vi.mock("../app-context", () => ({ useAuth: vi.fn() }));

const apiRequestMock = vi.mocked(apiRequest);
const useAuthMock = vi.mocked(useAuth);

const jobs = [
  { jobKey: "tushare.a", displayName: "任务 A", isEnabled: true, runtime: "dotnet" },
  { jobKey: "tushare.b", displayName: "任务 B", isEnabled: false, runtime: "python" },
  { jobKey: "lixinger.c", displayName: "任务 C", isEnabled: true, runtime: "dotnet" }
];

function renderPage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false, gcTime: 0 } } });
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter><AdminSyncPage /></MemoryRouter>
    </QueryClientProvider>
  );
}

describe("AdminSyncPage 批量范围启用状态筛选", () => {
  beforeEach(() => {
    apiRequestMock.mockReset();
    apiRequestMock.mockImplementation((path: string) => {
      if (path.startsWith("/admin/sync/jobs")) return Promise.resolve(jobs);
      if (path.startsWith("/admin/sync/stats")) return Promise.resolve({});
      if (path.startsWith("/admin/sync/runs")) return Promise.resolve({ items: [], total: 0, page: 1, pageSize: 10, totalPages: 1 });
      return Promise.resolve({ items: [], total: 0 });
    });
    useAuthMock.mockReturnValue({
      isAuthenticated: true, hasPermission: () => true, signOut: vi.fn()
    } as any);
  });

  it("范围下拉提供已启用 / 未启用选项并带数量", async () => {
    renderPage();
    const select = await screen.findByLabelText("批量操作范围");
    await waitFor(() => expect(select).toHaveTextContent(/已启用/));

    expect(select).toHaveTextContent("搜索结果（3）");
    expect(select).toHaveTextContent("当前页（3）");
    expect(select).toHaveTextContent("已启用（2）");
    expect(select).toHaveTextContent("未启用（1）");
  });

  it("选中已启用后批量禁用只提交已启用的任务", async () => {
    const user = userEvent.setup();
    renderPage();
    const select = await screen.findByLabelText("批量操作范围");
    await user.selectOptions(select, "enabled");

    const bulkApi = apiRequestMock.mockImplementation((path: string, options?: any) => {
      if (path === "/admin/sync/jobs/bulk-enabled") return Promise.resolve({ changed: 2 });
      if (path.startsWith("/admin/sync/jobs")) return Promise.resolve(jobs);
      if (path.startsWith("/admin/sync/stats")) return Promise.resolve({});
      if (path.startsWith("/admin/sync/runs")) return Promise.resolve({ items: [], total: 0, page: 1, pageSize: 10, totalPages: 1 });
      return Promise.resolve({ items: [], total: 0 });
    });
    await user.click(screen.getByRole("button", { name: /一键禁用/ }));

    await waitFor(() => {
      const call = bulkApi.mock.calls.find(([p]) => p === "/admin/sync/jobs/bulk-enabled");
      expect(call).toBeTruthy();
      const body = JSON.parse(call![1].body as string);
      expect(body.isEnabled).toBe(false);
      expect(body.jobKeys).toEqual(["tushare.a", "lixinger.c"]);
    });
  });
});
