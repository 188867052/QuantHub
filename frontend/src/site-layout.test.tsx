import { fireEvent, render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import { describe, expect, it } from "vitest";
import { Brand } from "./site-layout";

const renderBrand = () => render(<MemoryRouter><Brand /></MemoryRouter>);

describe("左上角品牌名（QH-42 去掉站点切换下拉）", () => {
  it("渲染为指向首页的品牌链接，品牌名为 quanthub", () => {
    renderBrand();
    const brand = screen.getByRole("link", { name: "QuantHub 首页" });
    expect(brand).toHaveAttribute("href", "/");
    expect(brand).toHaveTextContent("quanthub");
  });

  it("不再渲染切换站点按钮、站点菜单与站点清单文案", () => {
    renderBrand();
    expect(screen.queryByRole("button", { name: "切换站点" })).not.toBeInTheDocument();
    expect(screen.queryByRole("menu", { name: "切换站点" })).not.toBeInTheDocument();
    expect(screen.queryByText("站点均已接入 SSO，登录一次即可访问")).not.toBeInTheDocument();
    expect(screen.queryByText("当前")).not.toBeInTheDocument();
  });

  it("点击品牌不会展开任何下拉", () => {
    renderBrand();
    fireEvent.click(screen.getByRole("link", { name: "QuantHub 首页" }));
    expect(screen.queryByRole("menu", { name: "切换站点" })).not.toBeInTheDocument();
    expect(screen.queryByText("Agent Pilot")).not.toBeInTheDocument();
  });
});
