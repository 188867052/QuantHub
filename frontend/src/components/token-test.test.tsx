import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { TokenTestResultView } from "./token-test";

describe("TokenTestResultView", () => {
  it("测试通过时展示通过徽章、邮箱、到期与剩余额度", () => {
    render(<TokenTestResultView testing={false} error=""
      result={{ valid: true, message: "token 有效", email: "me@example.com", tokenPrefix: "qf_abc12345",
        expiresAtUtc: "2027-01-20T00:00:00", matched: true, dailyLimit: 5000, todayCalls: 3, remainingToday: 4997 }} />);

    expect(screen.getByText("测试通过")).toBeInTheDocument();
    expect(screen.getByText("token 有效")).toBeInTheDocument();
    expect(screen.getByText("me@example.com")).toBeInTheDocument();
    expect(screen.getByText("4,997 次")).toBeInTheDocument();
  });

  it("测试失败时展示原因且不显示配额明细", () => {
    render(<TokenTestResultView testing={false} error=""
      result={{ valid: false, message: "token 已过期", email: "me@example.com" }} />);

    expect(screen.getByText("测试失败")).toBeInTheDocument();
    expect(screen.getByText("token 已过期")).toBeInTheDocument();
    expect(screen.queryByText(/剩余额度/)).not.toBeInTheDocument();
  });

  it("测试中显示加载态，错误时显示错误", () => {
    const { rerender } = render(<TokenTestResultView testing={true} error="" result={null} />);
    expect(screen.getByText("测试中…")).toBeInTheDocument();
    rerender(<TokenTestResultView testing={false} error="网络错误" result={null} />);
    expect(screen.getByText("网络错误")).toBeInTheDocument();
  });
});
