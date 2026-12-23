import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { render, screen, waitFor, within } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiRequest } from "../api";
import { useAuth } from "../app-context";
import AdminDataApiUsagePage from "./AdminDataApiUsagePage";

vi.mock("../api", async (importOriginal) => {
  const actual = await importOriginal<typeof import("../api")>();
  return { ...actual, apiRequest: vi.fn() };
});
vi.mock("../app-context", () => ({ useAuth: vi.fn() }));

const apiRequestMock = vi.mocked(apiRequest);
const useAuthMock = vi.mocked(useAuth);

const apiItems = Array.from({ length: 25 }, (_, index) => ({
  key: `daily-${String(index + 1).padStart(2, "0")}`,
  todayCalls: 25 - index,
  totalCalls: 100 - index,
  rejectedToday: 0,
  lastCalledAtUtc: "2026-12-23T10:00:00Z"
}));

function renderPage() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false, gcTime: 0 } } });
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter><AdminDataApiUsagePage /></MemoryRouter>
    </QueryClientProvider>
  );
}

function apiSection() {
  const heading = screen.getByRole("heading", { name: "按接口统计（今日）" });
  return heading.closest("section") as HTMLElement;
}

describe("AdminDataApiUsagePage 按接口统计分页", () => {
  beforeEach(() => {
    apiRequestMock.mockReset();
    apiRequestMock.mockResolvedValue({
      overview: { todayCalls: 100, totalCalls: 100, todayCustomers: 1, rejectedToday: 0, limitedCustomers: 0, lastCalledAtUtc: "2026-12-23T10:00:00Z" },
      customers: {
        items: [{ email: "demo@quantfold.dev", signedIn: true, todayCalls: 100, totalCalls: 100, rejectedToday: 0, dailyLimit: 0, lastCalledAtUtc: "2026-12-23T10:00:00Z" }],
        total: 1, page: 1, pageSize: 20
      },
      apis: apiItems
    });
    useAuthMock.mockReturnValue({
      isAuthenticated: true, hasPermission: () => true, signOut: vi.fn()
    } as any);
  });

  it("默认每页 20 条并可翻页、切换每页条数", async () => {
    const user = userEvent.setup();
    renderPage();

    await waitFor(() => expect(screen.getByText("第 1 / 2 页 · 共 25 个接口")).toBeInTheDocument());
    const section = apiSection();
    expect(within(section).getAllByRole("row")).toHaveLength(21); // 表头 + 20 行
    expect(within(section).getByText("daily-01")).toBeInTheDocument();
    expect(within(section).queryByText("daily-21")).not.toBeInTheDocument();

    await user.click(within(section).getByRole("button", { name: "下一页" }));
    expect(screen.getByText("第 2 / 2 页 · 共 25 个接口")).toBeInTheDocument();
    expect(within(section).getAllByRole("row")).toHaveLength(6); // 表头 + 5 行
    expect(within(section).getByText("daily-21")).toBeInTheDocument();
    expect(within(section).queryByText("daily-01")).not.toBeInTheDocument();

    await user.selectOptions(within(section).getByRole("combobox"), "50");
    expect(screen.getByText("第 1 / 1 页 · 共 25 个接口")).toBeInTheDocument();
    expect(within(section).getAllByRole("row")).toHaveLength(26); // 表头 + 25 行
  });
});
