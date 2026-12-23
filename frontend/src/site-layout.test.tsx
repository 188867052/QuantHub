import { fireEvent, render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { describe, expect, it } from "vitest";
import { Brand } from "./site-layout";
import { SSO_SITES } from "./lib/sites";

const renderBrand = () => render(<MemoryRouter><Brand /></MemoryRouter>);

describe("左上角品牌名站点切换", () => {
  it("默认收起，只有一个切换站点按钮，品牌名为 quanthub", () => {
    renderBrand();
    expect(screen.getByRole("button", { name: "切换站点" })).toHaveAttribute("aria-expanded", "false");
    expect(screen.getByRole("button", { name: "切换站点" })).toHaveTextContent("quanthub");
    expect(screen.queryByRole("menu", { name: "切换站点" })).not.toBeInTheDocument();
  });

  it("点击展开下拉，列出 SSO_SITES 里的站点", () => {
    renderBrand();
    fireEvent.click(screen.getByRole("button", { name: "切换站点" }));
    expect(screen.getByRole("button", { name: "切换站点" })).toHaveAttribute("aria-expanded", "true");
    expect(screen.getByRole("menu", { name: "切换站点" })).toBeInTheDocument();
    SSO_SITES.forEach((site) => {
      expect(screen.getByText(site.name)).toBeInTheDocument();
      expect(screen.getByText(site.description)).toBeInTheDocument();
    });
  });

  it("本站标记为当前、用站内链接；其他站点新窗口打开", () => {
    renderBrand();
    fireEvent.click(screen.getByRole("button", { name: "切换站点" }));
    const current = screen.getByText("当前").closest("a");
    expect(current).toHaveAttribute("href", "/");
    const jira = screen.getByText("Agent Pilot").closest("a");
    expect(jira).toHaveAttribute("href", "http://122.51.32.81:8082/");
    expect(jira).toHaveAttribute("target", "_blank");
    expect(jira).toHaveAttribute("rel", "noreferrer");
    const sso = screen.getByText("SSO").closest("a");
    expect(sso).toHaveAttribute("href", "http://122.51.32.81:8083/");
    expect(sso).toHaveAttribute("target", "_blank");
    expect(sso).toHaveAttribute("rel", "noreferrer");
  });

  it("点击站点后收起下拉", () => {
    renderBrand();
    fireEvent.click(screen.getByRole("button", { name: "切换站点" }));
    fireEvent.click(screen.getByText("当前").closest("a"));
    expect(screen.queryByRole("menu", { name: "切换站点" })).not.toBeInTheDocument();
  });

  it("按 Escape 收起下拉", () => {
    renderBrand();
    fireEvent.click(screen.getByRole("button", { name: "切换站点" }));
    fireEvent.keyDown(document, { key: "Escape" });
    expect(screen.queryByRole("menu", { name: "切换站点" })).not.toBeInTheDocument();
  });
});
