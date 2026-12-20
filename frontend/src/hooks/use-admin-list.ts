import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { keepPreviousData, useQuery, useQueryClient } from "@tanstack/react-query";
import { apiRequest, toQuery } from "../api";

/**
 * 后台列表页通用 Hook：分页、搜索、请求结果与手动刷新。
 *
 * 请求交给 TanStack Query 管理：queryKey 由 path + 分页 + 搜索 + 筛选条件组成，
 * 缓存、竞态取消、loading 与错误状态不再手写；页面仍然只维护自己的筛选/弹窗状态。
 * 对外 API 保持原样，因此 13 个列表页无需改动。
 */
const EMPTY_ITEMS: any[] = [];

export interface AdminListPick {
  items: any[];
  total: number;
  page?: number;
}

export interface UseAdminListOptions {
  path: string;
  enabled?: boolean;
  filters?: Record<string, unknown>;
  initialPageSize?: number;
  onUnauthorized?: () => void;
  select?: (response: any) => AdminListPick;
}

const defaultPick = (response: any): AdminListPick => ({
  items: response?.items ?? EMPTY_ITEMS,
  total: response?.total ?? 0,
  page: response?.page
});

export function useAdminList({
  path,
  enabled = true,
  filters = {},
  initialPageSize = 20,
  onUnauthorized,
  select
}: UseAdminListOptions) {
  const [page, setPage] = useState(1);
  const [pageSize, setPageSizeState] = useState(initialPageSize);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  // 表单校验等页面级错误覆盖请求错误；null 表示跟随 Query 的错误状态。
  const [errorOverride, setErrorOverride] = useState(null);
  const queryClient = useQueryClient();

  // 回调每次渲染都可能是新函数，用 ref 持有，避免 queryFn 依赖抖动。
  const unauthorizedRef = useRef(onUnauthorized);
  unauthorizedRef.current = onUnauthorized;
  const selectRef = useRef(select);
  selectRef.current = select;
  const pick = useCallback(
    (response) => (selectRef.current ? selectRef.current(response) : defaultPick(response)),
    []
  );

  // 筛选条件是页面每次渲染新建的对象，hashQueryKey 会按结构比较，内容不变就不会重复请求。
  const queryKey = useMemo(
    () => ["admin-list", path, page, pageSize, appliedSearch, filters],
    [path, page, pageSize, appliedSearch, filters]
  );

  const query = useQuery({
    queryKey,
    queryFn: async () => {
      const queryString = toQuery({ page, pageSize, search: appliedSearch, ...filters });
      try {
        return await apiRequest(`${path}?${queryString}`);
      } catch (requestError) {
        if (requestError?.status === 401) unauthorizedRef.current?.();
        throw requestError;
      }
    },
    enabled,
    retry: false,
    refetchOnWindowFocus: false,
    // 翻页时保留上一页数据，避免列表短暂空白（原 Hook 的行为）。
    placeholderData: keepPreviousData
  });

  const error = errorOverride ?? query.error?.message ?? "";

  // 与旧实现一致：一次成功响应会清掉页面级错误；请求失败则以请求错误为准。
  useEffect(() => {
    if (query.data) setErrorOverride(null);
  }, [query.data]);
  useEffect(() => {
    if (query.error) setErrorOverride(null);
  }, [query.error]);

  // 服务端会把越界页码夹到最后一页，这里同步回来避免分页显示与实际不符。
  // 只在拿到新的响应对象时校正一次，防止 placeholderData 把用户刚点的页码回退。
  const lastClampedDataRef = useRef(null);
  useEffect(() => {
    if (!query.data || lastClampedDataRef.current === query.data) return;
    lastClampedDataRef.current = query.data;
    const picked = pick(query.data);
    if (picked.page && picked.page !== page) setPage(picked.page);
  }, [query.data, page, pick]);

  const submitSearch = useCallback((value) => {
    setAppliedSearch((value ?? "").trim());
    setPage(1);
  }, []);

  const changePageSize = useCallback((size) => {
    setPageSizeState(size);
    setPage(1);
  }, []);

  const reload = useCallback(() => {
    void query.refetch();
  }, [query.refetch]);

  // 页面手动设置错误（表单校验、导出失败等），保持与 React setState 相同的取值语义。
  const setError = useCallback((value) => {
    setErrorOverride(typeof value === "function" ? value(error) : value);
  }, [error]);

  // 本地改列表数据（如行内上下架、状态更新后同步当前页），不用重新请求整个列表。
  const mutate = useCallback((updater) => {
    queryClient.setQueryData(queryKey, (previous) =>
      previous == null ? previous : updater(previous));
  }, [queryClient, queryKey]);

  const data = query.data ?? null;
  const picked = data ? pick(data) : defaultPick(null);

  return {
    data,
    items: picked.items,
    total: picked.total,
    totalPages: Math.max(1, Math.ceil(picked.total / pageSize)),
    page,
    pageSize,
    setPage,
    setPageSize: changePageSize,
    search,
    setSearch,
    appliedSearch,
    submitSearch,
    busy: query.isFetching,
    error,
    setError,
    reload,
    mutate
  };
}
