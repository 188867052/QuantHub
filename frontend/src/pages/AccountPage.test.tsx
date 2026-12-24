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

function mockAccountData(tokens: unknown[], trials: unknown[] = []) {
  apiRequestMock.mockImplementation((path) => {
    if (path === "/my-tokens") return Promise.resolve({ email: "me@example.com", items: tokens });
    if (path === "/trial-requests/mine") return Promise.resolve({ email: "me@example.com", items: trials });
    return Promise.resolve(null);
  });
}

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
    mockAccountData([activeToken]);
    renderPage();

    const code = await screen.findByText(maskToken(activeToken.token));
    expect(code).toHaveAttribute("title", activeToken.token);
    expect(apiRequestMock).toHaveBeenCalledWith("/my-tokens");
    expect(screen.getByText(/12 次/)).toBeInTheDocument();
    expect(screen.getByText("生效中")).toBeInTheDocument();
  });

  it("点击复制按钮复制完整 token 并显示已复制", async () => {
    mockAccountData([activeToken]);
    copyTextMock.mockResolvedValue(true);
    renderPage();

    await screen.findByText(maskToken(activeToken.token));
    fireEvent.click(screen.getByRole("button", { name: "复制" }));
    await waitFor(() => expect(copyTextMock).toHaveBeenCalledWith(activeToken.token));
    expect(await screen.findByText("已复制")).toBeInTheDocument();
  });

  it("无 token 时显示申请引导", async () => {
    mockAccountData([]);
    renderPage();

    expect(await screen.findByText(/当前邮箱还没有 API token/)).toBeInTheDocument();
    expect(screen.getByText("去申请Token")).toBeInTheDocument();
  });

  it("历史 token 无明文时提示重新申请", async () => {
    mockAccountData([{ ...activeToken, token: null, isActive: false }]);
    renderPage();

    expect(await screen.findByText(/历史 token 无法查看明文/)).toBeInTheDocument();
  });

  it("点击测试 token 调用 my-tokens 测试接口并展示结果", async () => {
    mockAccountData([activeToken]);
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

  it("已提交 Token 申请时展示申请状态，且不再显示申请Token链接", async () => {
    mockAccountData([], [{
      id: 7, company: "示例科技", purpose: "接入行情数据", status: "Pending",
      reviewNote: null, createdAtUtc: "2026-12-23T00:00:00", reviewedAtUtc: null, tokenId: null
    }]);
    renderPage();

    expect(await screen.findByText("待审批")).toBeInTheDocument();
    expect(screen.getByText("公司：示例科技")).toBeInTheDocument();
    expect(screen.getByText("用途：接入行情数据")).toBeInTheDocument();
    expect(screen.queryByRole("link", { name: /申请Token/ })).not.toBeInTheDocument();
    expect(screen.getByText(/Token 申请已提交，审批通过后 API token/)).toBeInTheDocument();
    expect(apiRequestMock).toHaveBeenCalledWith("/trial-requests/mine");
  });

  it("审批通过的 Token 申请展示审批备注，同时仍展示已签发 token", async () => {
    mockAccountData([activeToken], [{
      id: 8, company: null, purpose: null, status: "Approved",
      reviewNote: "已开通 30 天试用", createdAtUtc: "2026-12-21T00:00:00",
      reviewedAtUtc: "2026-12-21T01:00:00", tokenId: 1
    }]);
    renderPage();

    expect(await screen.findByText("已通过")).toBeInTheDocument();
    expect(screen.getByText(/已开通 30 天试用/)).toBeInTheDocument();
    expect(screen.getByText(maskToken(activeToken.token))).toBeInTheDocument();
    expect(screen.queryByRole("link", { name: /申请Token/ })).not.toBeInTheDocument();
  });

  it("账户页不再展示修改密码与退出登录按钮", async () => {
    mockAccountData([]);
    renderPage();

    expect(await screen.findByText("我的账户")).toBeInTheDocument();
    expect(screen.queryByRole("button", { name: /修改密码/ })).not.toBeInTheDocument();
    expect(screen.queryByRole("button", { name: /退出登录/ })).not.toBeInTheDocument();
    expect(screen.queryByText(/修改密码后，当前会话会刷新/)).not.toBeInTheDocument();
  });
});
