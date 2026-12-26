import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import AdminLogsPage from "./AdminLogsPage";

vi.mock("../api", async (importOriginal) => {
  const actual = await importOriginal<typeof import("../api")>();
  return { ...actual, apiRequest: vi.fn() };
});
vi.mock("../app-context", () => ({ useAuth: vi.fn() }));

const apiRequestMock = vi.mocked(apiRequest);
const useAuthMock = vi.mocked(useAuth);

function renderPage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false, gcTime: 0 } } });
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter><AdminLogsPage /></MemoryRouter>
    </QueryClientProvider>
  );
}

describe("AdminLogsPage Swagger 入口", () => {
  beforeEach(() => {
    apiRequestMock.mockReset();
    apiRequestMock.mockResolvedValue({ items: [], total: 0, page: 1, pageSize: 20, totalPages: 1 });
    useAuthMock.mockReturnValue({
      isAuthenticated: true, hasPermission: () => true, signOut: vi.fn()
    } as any);
  });

  it("提供指向当前站点同源 Swagger 文档的新窗口链接（不写死主机地址）", () => {
    renderPage();

    const link = screen.getByRole("link", { name: /Swagger API 文档/ });
    expect(link).toHaveAttribute("href", `${window.location.origin}/swagger/index.html`);
    expect(link).toHaveAttribute("target", "_blank");
    expect(link).toHaveAttribute("rel", "noreferrer");
  });
});
