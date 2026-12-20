import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { act, renderHook, waitFor } from "@testing-library/react";
import type { ReactNode } from "react";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { apiRequest } from "../api";
import { useAdminList } from "./use-admin-list";

vi.mock("../api", async (importOriginal) => {
  const actual = await importOriginal<typeof import("../api")>();
  return { ...actual, apiRequest: vi.fn() };
});

const apiRequestMock = vi.mocked(apiRequest);

function createWrapper() {
  const queryClient = new QueryClient({
    defaultOptions: { queries: { retry: false, gcTime: 0 } }
  });
  return function Wrapper({ children }: { children?: ReactNode }) {
    return <QueryClientProvider client={queryClient}>{children}</QueryClientProvider>;
  };
}

function errorWithStatus(message: string, status: number) {
  const error = new Error(message) as Error & { status: number };
  error.status = status;
  return error;
}

describe("useAdminList", () => {
  beforeEach(() => {
    apiRequestMock.mockReset();
    apiRequestMock.mockImplementation(async (path) => {
      const page = Number(new URLSearchParams(path.split("?")[1]).get("page") ?? 1);
      return { items: [{ id: page }], total: 40, page };
    });
  });

  it("按默认分页参数请求并暴露列表状态", async () => {
    const { result } = renderHook(() => useAdminList({ path: "/admin/rows" }), {
      wrapper: createWrapper()
    });

    await waitFor(() => expect(result.current.items).toHaveLength(1));
    expect(apiRequestMock).toHaveBeenCalledWith("/admin/rows?page=1&pageSize=20");
    expect(result.current.total).toBe(40);
    expect(result.current.totalPages).toBe(2);
    expect(result.current.busy).toBe(false);
    expect(result.current.error).toBe("");
  });

  it("提交搜索时去掉首尾空格并回到第一页", async () => {
    const { result } = renderHook(() => useAdminList({ path: "/admin/rows" }), {
      wrapper: createWrapper()
    });
    await waitFor(() => expect(result.current.items).toHaveLength(1));

    act(() => result.current.setPage(2));
    await waitFor(() => expect(apiRequestMock).toHaveBeenLastCalledWith("/admin/rows?page=2&pageSize=20"));

    act(() => result.current.setSearch("  abc  "));
    act(() => result.current.submitSearch(result.current.search));
    await waitFor(() => expect(apiRequestMock).toHaveBeenLastCalledWith(
      "/admin/rows?page=1&pageSize=20&search=abc"));
    expect(result.current.page).toBe(1);
    expect(result.current.appliedSearch).toBe("abc");
  });

  it("筛选条件变化后带上新参数重新请求", async () => {
    const { result, rerender } = renderHook(
      ({ status }) => useAdminList({ path: "/admin/rows", filters: { status } }),
      { wrapper: createWrapper(), initialProps: { status: "" } }
    );
    await waitFor(() => expect(result.current.items).toHaveLength(1));

    rerender({ status: "open" });
    await waitFor(() => expect(apiRequestMock).toHaveBeenLastCalledWith(
      "/admin/rows?page=1&pageSize=20&status=open"));
  });

  it("服务端夹页时同步当前页码", async () => {
    apiRequestMock.mockResolvedValue({ items: [{ id: 3 }], total: 40, page: 3 });
    const { result } = renderHook(() => useAdminList({ path: "/admin/rows" }), {
      wrapper: createWrapper()
    });
    await waitFor(() => expect(result.current.page).toBe(3));
    expect(result.current.items[0].id).toBe(3);
  });

  it("reload 重新请求，mutate 只改本地缓存", async () => {
    const { result } = renderHook(() => useAdminList({ path: "/admin/rows" }), {
      wrapper: createWrapper()
    });
    await waitFor(() => expect(result.current.items).toHaveLength(1));
    const callsBeforeMutate = apiRequestMock.mock.calls.length;

    act(() => result.current.mutate((previous) => ({ ...previous, items: [{ id: 999 }] })));
    await waitFor(() => expect(result.current.items[0].id).toBe(999));
    expect(apiRequestMock).toHaveBeenCalledTimes(callsBeforeMutate);

    act(() => result.current.reload());
    await waitFor(() => expect(apiRequestMock.mock.calls.length).toBeGreaterThan(callsBeforeMutate));
  });

  it("请求错误、页面级错误与清空错误的优先级正确", async () => {
    apiRequestMock.mockRejectedValue(errorWithStatus("服务出错", 500));
    const { result } = renderHook(() => useAdminList({ path: "/admin/rows" }), {
      wrapper: createWrapper()
    });
    await waitFor(() => expect(result.current.error).toBe("服务出错"));

    act(() => result.current.setError("请先填写表单"));
    expect(result.current.error).toBe("请先填写表单");
    act(() => result.current.setError((current) => `${current}！`));
    expect(result.current.error).toBe("请先填写表单！");
    act(() => result.current.setError(""));
    expect(result.current.error).toBe("");
  });

  it("401 时调用 onUnauthorized 回调", async () => {
    apiRequestMock.mockRejectedValue(errorWithStatus("登录失效", 401));
    const onUnauthorized = vi.fn();
    renderHook(() => useAdminList({ path: "/admin/rows", onUnauthorized }), {
      wrapper: createWrapper()
    });

    await waitFor(() => expect(onUnauthorized).toHaveBeenCalledTimes(1));
  });

  it("enabled=false 时不发请求", async () => {
    const { result } = renderHook(() => useAdminList({ path: "/admin/rows", enabled: false }), {
      wrapper: createWrapper()
    });

    expect(apiRequestMock).not.toHaveBeenCalled();
    expect(result.current.items).toEqual([]);
  });

  it("用 select 读取包在子对象里的分页数据", async () => {
    apiRequestMock.mockResolvedValue({ customers: { items: [{ id: 1 }], total: 7, page: 2 } });
    const { result } = renderHook(() => useAdminList({
      path: "/admin/customers",
      select: (response) => ({
        items: response?.customers?.items ?? [],
        total: response?.customers?.total ?? 0,
        page: response?.customers?.page
      })
    }), { wrapper: createWrapper() });

    await waitFor(() => expect(result.current.items[0].id).toBe(1));
    expect(result.current.total).toBe(7);
    expect(result.current.page).toBe(2);
    expect(result.current.data.customers.total).toBe(7);
  });
});
