import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { describe, expect, it } from "vitest";
import { AdminHeading } from "./admin-ui";

function renderHeading(props) {
  return render(<MemoryRouter><AdminHeading {...props} /></MemoryRouter>);
}

describe("AdminHeading", () => {
  it("渲染眉标、标题、说明与默认返回链接", () => {
    renderHeading({ eyebrow: "QUANTFOLD ADMIN · TEST", title: "测试页", description: "说明文字" });

    expect(screen.getByText("QUANTFOLD ADMIN · TEST")).toBeInTheDocument();
    expect(screen.getByRole("heading", { level: 1 })).toHaveTextContent("测试页");
    expect(screen.getByText("说明文字")).toBeInTheDocument();
    expect(screen.getByRole("link", { name: "← 返回管理后台" })).toHaveAttribute("href", "/admin");
  });

  it("backTo 为 null 时不渲染返回链接", () => {
    renderHeading({ eyebrow: "E", title: "T", description: "D", backTo: null });

    expect(screen.queryByRole("link")).not.toBeInTheDocument();
  });

  it("支持自定义返回目标、文案与外层 class", () => {
    const { container } = renderHeading({
      eyebrow: "E", title: "T", description: "D",
      backTo: "/admin/data-monitor", backLabel: "返回数据监控", className: "page-intro"
    });

    expect(container.firstChild).toHaveClass("page-intro");
    expect(screen.getByRole("link", { name: "← 返回数据监控" })).toHaveAttribute("href", "/admin/data-monitor");
  });
});
