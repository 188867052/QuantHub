import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import type { ReactNode } from "react";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import { copyText } from "../lib/clipboard";
import { maskToken } from "../lib/format";
import AccountPage from "./AccountPage";

vi.mock("../api", async (importOriginal) => {
  const actual = await importOriginal<typeof import("../api")>();
  return { ...actual, apiRequest: vi.fn() };
});
vi.mock("../app-context", () => ({ useAuth: vi.fn() }));
vi.mock("../site-layout", () => ({
  Layout: ({ children }) => <div>{children}</div>,
  SectionLabel: ({ children }) => <div>{children}</div>
}));
vi.mock("../components/password-dialog", () => ({ openPasswordDialog: vi.fn() }));
vi.mock("../lib/clipboard", () => ({ copyText: vi.fn() }));

const apiRequestMock = vi.mocked(apiRequest);
const useAuthMock = vi.mocked(useAuth);
const copyTextMock = vi.mocked(copyText);

function renderPage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false, gcTime: 0 } } });
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter><AccountPage /></MemoryRouter>
    </QueryClientProvider>
  );
}

const activeToken = {
  id: 1, tokenPrefix: "qf_abcdef12", token: "qf_" + "a".repeat(64),
  issuedAtUtc: "2026-12-21T00:00:00", expiresAtUtc: "2027-01-20T00:00:00",
  isEnabled: true, isActive: true, callCount: 12, lastCalledAtUtc: "2026-12-21T10:00:00"
};

describe("AccountPage 我的 API Token", () => {
  beforeEach(() => {
    apiRequestMock.mockReset();
    copyTextMock.mockReset();
    useAuthMock.mockReturnValue({
      accountEmail: "me@example.com", isAuthenticated: true, roles: ["user"],
      profileLoaded: true, signOut: vi.fn()
    } as any);
  });

  it("拉取本人 token 并展示脱敏明文与调用次数", async () => {
    apiRequestMock.mockResolvedValue({ email: "me@example.com", items: [activeToken] });
    renderPage();

    const code = await screen.findByText(maskToken(activeToken.token));
    expect(code).toHaveAttribute("title", activeToken.token);
    expect(apiRequestMock).toHaveBeenCalledWith("/my-tokens");
    expect(screen.getByText(/12 次/)).toBeInTheDocument();
    expect(screen.getByText("生效中")).toBeInTheDocument();
  });

  it("点击复制按钮复制完整 token 并显示已复制", async () => {
    apiRequestMock.mockResolvedValue({ email: "me@example.com", items: [activeToken] });
    copyTextMock.mockResolvedValue(true);
    renderPage();

    await screen.findByText(maskToken(activeToken.token));
    fireEvent.click(screen.getByRole("button", { name: "复制" }));
    await waitFor(() => expect(copyTextMock).toHaveBeenCalledWith(activeToken.token));
    expect(await screen.findByText("已复制")).toBeInTheDocument();
  });

  it("无 token 时显示申请引导", async () => {
    apiRequestMock.mockResolvedValue({ email: "me@example.com", items: [] });
    renderPage();

    expect(await screen.findByText(/当前邮箱还没有 API token/)).toBeInTheDocument();
  });

  it("历史 token 无明文时提示重新申请", async () => {
    apiRequestMock.mockResolvedValue({
      email: "me@example.com",
      items: [{ ...activeToken, token: null, isActive: false }]
    });
    renderPage();

    expect(await screen.findByText(/历史 token 无法查看明文/)).toBeInTheDocument();
  });

  it("点击测试 token 调用 my-tokens 测试接口并展示结果", async () => {
    apiRequestMock.mockImplementation((path) => {
      if (path === "/my-tokens") return Promise.resolve({ email: "me@example.com", items: [activeToken] });
      if (path === "/my-tokens/test") return Promise.resolve({
        valid: true, message: "token 有效，今日剩余 4997 次调用额度。", email: "me@example.com",
        tokenPrefix: "qf_abcdef12", matched: true, dailyLimit: 5000, todayCalls: 3, remainingToday: 4997
      });
      return Promise.resolve(null);
    });
    renderPage();

    await screen.findByText(maskToken(activeToken.token));
    fireEvent.click(screen.getByRole("button", { name: "测试 Token" }));
    expect(await screen.findByText("测试通过")).toBeInTheDocument();
    expect(screen.getByText(/今日剩余 4997 次/)).toBeInTheDocument();
    expect(apiRequestMock).toHaveBeenCalledWith("/my-tokens/test", {
      method: "POST", body: JSON.stringify({ token: activeToken.token })
    });
  });
});
