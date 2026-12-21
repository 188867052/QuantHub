import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import AdminVariablesPage from "./AdminVariablesPage";

vi.mock("../api", async (importOriginal) => {
  const actual = await importOriginal<typeof import("../api")>();
  return { ...actual, apiRequest: vi.fn() };
});
vi.mock("../app-context", () => ({ useAuth: vi.fn() }));

const apiRequestMock = vi.mocked(apiRequest);
const useAuthMock = vi.mocked(useAuth);

function renderPage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false, gcTime: 0 } } });
  return render(<QueryClientProvider client={queryClient}><MemoryRouter><AdminVariablesPage /></MemoryRouter></QueryClientProvider>);
}

describe("AdminVariablesPage 购买功能开关", () => {
  beforeEach(() => {
    apiRequestMock.mockReset();
    useAuthMock.mockReturnValue({ isAuthenticated: true, hasPermission: () => true } as any);
    // 列表 + 两个开关读取；默认都开启。
    apiRequestMock.mockImplementation((path) => {
      if (path === "/admin/system-variables/demo-login") return Promise.resolve(true);
      if (path === "/admin/system-variables/purchase") return Promise.resolve(true);
      if (typeof path === "string" && path.startsWith("/admin/system-variables")) {
        return Promise.resolve({ items: [], total: 0, page: 1, pageSize: 20, totalPages: 1 });
      }
      return Promise.resolve(null);
    });
  });

  it("关闭购买功能时写入 Purchase.Enabled=false", async () => {
    renderPage();
    const toggle = await screen.findByRole("switch", { name: /启用购买功能/ });

    fireEvent.click(toggle);

    await waitFor(() => expect(apiRequestMock).toHaveBeenCalledWith("/admin/system-variables", {
      method: "POST",
      body: expect.stringContaining('"variableName":"Purchase.Enabled"')
    }));
    const call = apiRequestMock.mock.calls.find(([path, options]) =>
      path === "/admin/system-variables" && String(options?.body ?? "").includes("Purchase.Enabled"));
    expect(String(call?.[1]?.body)).toContain('"variableValue":"false"');
    expect(await screen.findByText(/购买功能已关闭/)).toBeInTheDocument();
  });
});
