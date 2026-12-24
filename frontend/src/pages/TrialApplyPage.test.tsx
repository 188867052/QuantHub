import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import TrialApplyPage from "./TrialApplyPage";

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
  return render(<MemoryRouter><TrialApplyPage /></MemoryRouter>);
}

describe("TrialApplyPage", () => {
  beforeEach(() => {
    apiRequestMock.mockReset();
    useAuthMock.mockReturnValue({ accountEmail: "", isAuthenticated: false } as any);
  });

  it("提交申请调用 trial-requests 接口并显示成功提示", async () => {
    apiRequestMock.mockResolvedValue({ message: "ok" });
    renderPage();
    expect(screen.getByRole("heading", { name: "申请Token" })).toBeInTheDocument();
    expect(screen.queryByText("申请试用")).not.toBeInTheDocument();

    fireEvent.change(screen.getByLabelText(/邮箱/), { target: { value: "user@example.com" } });
    fireEvent.change(screen.getByLabelText(/公司/), { target: { value: "Acme" } });
    fireEvent.change(screen.getByLabelText(/用途/), { target: { value: "量化研究" } });
    fireEvent.click(screen.getByRole("button", { name: /提交申请/ }));

    await waitFor(() => expect(apiRequestMock).toHaveBeenCalledWith("/trial-requests", {
      method: "POST",
      body: JSON.stringify({ email: "user@example.com", company: "Acme", purpose: "量化研究" })
    }));
    expect(await screen.findByText("申请已提交")).toBeInTheDocument();
    expect(screen.getByText(/user@example.com/)).toBeInTheDocument();
  });

  it("登录用户预填邮箱", () => {
    useAuthMock.mockReturnValue({ accountEmail: "vip@example.com", isAuthenticated: true } as any);
    renderPage();
    expect(screen.getByLabelText(/邮箱/)).toHaveValue("vip@example.com");
  });

  it("提交失败时展示错误信息", async () => {
    apiRequestMock.mockRejectedValue(new Error("该邮箱已有待审批的申请"));
    renderPage();
    fireEvent.change(screen.getByLabelText(/邮箱/), { target: { value: "user@example.com" } });
    fireEvent.click(screen.getByRole("button", { name: /提交申请/ }));
    expect(await screen.findByRole("alert")).toHaveTextContent("该邮箱已有待审批的申请");
  });
});
