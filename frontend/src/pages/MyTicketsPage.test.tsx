import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import MyTicketsPage from "./MyTicketsPage";

vi.mock("../api", async (importOriginal) => {
  const actual = await importOriginal<typeof import("../api")>();
  return { ...actual, apiRequest: vi.fn() };
});
vi.mock("../app-context", () => ({ useAuth: vi.fn() }));
vi.mock("../site-layout", () => ({
  Layout: ({ children }) => <div>{children}</div>,
  SectionLabel: ({ children }) => <div>{children}</div>
}));

const apiRequestMock = vi.mocked(apiRequest);
const useAuthMock = vi.mocked(useAuth);

function renderPage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false, gcTime: 0 } } });
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter><MyTicketsPage /></MemoryRouter>
    </QueryClientProvider>
  );
}

describe("MyTicketsPage 我的工单", () => {
  beforeEach(() => {
    apiRequestMock.mockReset();
    useAuthMock.mockReturnValue({ accountEmail: "me@example.com", isAuthenticated: true } as any);
  });

  it("拉取并展示当前账户的工单列表与统计", async () => {
    apiRequestMock.mockResolvedValue([
      {
        id: 7, type: "Support", status: "InProgress", subject: "行情接口报错",
        message: "请求 daily 接口返回 500。", createdAtUtc: "2026-12-21T10:00:00"
      }
    ]);
    renderPage();

    expect(await screen.findByText(/#7/)).toBeInTheDocument();
    expect(screen.getByText("行情接口报错")).toBeInTheDocument();
    expect(screen.getByText("请求 daily 接口返回 500。")).toBeInTheDocument();
    expect(screen.getAllByText("处理中").length).toBeGreaterThanOrEqual(1);
    expect(screen.getByText("客服咨询")).toBeInTheDocument();
    expect(apiRequestMock).toHaveBeenCalledWith("/support-tickets/mine");
  });

  it("无工单时显示引导链接", async () => {
    apiRequestMock.mockResolvedValue([]);
    renderPage();

    expect(await screen.findByText("还没有工单")).toBeInTheDocument();
    expect(screen.getByRole("link", { name: /去提交工单/ })).toHaveAttribute("href", "/support");
  });

  it("未登录时提示登录", () => {
    useAuthMock.mockReturnValue({ accountEmail: null, isAuthenticated: false } as any);
    renderPage();

    expect(screen.getByText(/登录后可查看工单记录/)).toBeInTheDocument();
    expect(apiRequestMock).not.toHaveBeenCalled();
  });
});
