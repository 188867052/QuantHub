import { useCallback, useEffect, useRef, useState } from "react";
import { apiRequest, toQuery } from "../api.js";

/**
 * 后台列表页的通用状态：分页、搜索、请求结果、加载/错误与手动刷新。
 * 页面只需要再维护自己的筛选条件和弹窗/表单状态，避免每个列表页写 8~10 个 useState。
 *
 * filters 里的字段会作为额外查询参数透传（如 { status }、{ sortBy, sortDir }），
 * 因此页面切换筛选条件时直接改自己的状态即可，请求会自动带上新参数。
 */
const EMPTY_ITEMS = [];

const defaultPick = (response) => ({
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
}) {
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(initialPageSize);
  const [search, setSearch] = useState("");
  const [appliedSearch, setAppliedSearch] = useState("");
  const [data, setData] = useState(null);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [reloadKey, setReloadKey] = useState(0);

  // 回调每次渲染都是新函数，用 ref 持有，避免把请求 effect 变成死循环。
  const unauthorizedRef = useRef(onUnauthorized);
  unauthorizedRef.current = onUnauthorized;
  // 部分接口把分页数据包在子对象里（如 data.customers），用 select 取出统一结构。
  const selectRef = useRef(select);
  selectRef.current = select;
  const pick = (response) => (selectRef.current ? selectRef.current(response) : defaultPick(response));

  // filters 是页面每次渲染新建的对象，用序列化结果作为依赖即可。
  const filterKey = JSON.stringify(filters);

  useEffect(() => {
    if (!enabled) return undefined;
    let active = true;
    setBusy(true);
    const query = toQuery({ page, pageSize, search: appliedSearch, ...filters });
    apiRequest(`${path}?${query}`)
      .then((response) => {
        if (!active) return;
        setData(response);
        setError("");
        // 后端会把越界页码夹到最后一页，这里同步回来避免分页显示与实际不符。
        const picked = pick(response);
        if (picked.page && picked.page !== page) setPage(picked.page);
      })
      .catch((requestError) => {
        if (!active) return;
        if (requestError.status === 401 && unauthorizedRef.current) unauthorizedRef.current();
        else setError(requestError.message);
      })
      .finally(() => { if (active) setBusy(false); });
    return () => { active = false; };
  }, [enabled, path, page, pageSize, appliedSearch, filterKey, reloadKey]);

  const submitSearch = useCallback((value) => {
    setAppliedSearch((value ?? "").trim());
    setPage(1);
  }, []);

  const changePageSize = useCallback((size) => {
    setPageSize(size);
    setPage(1);
  }, []);

  const reload = useCallback(() => setReloadKey((key) => key + 1), []);

  // 本地改列表数据（如行内上下架、状态更新后同步当前页），不用重新请求整个列表。
  const mutate = useCallback((updater) => {
    setData((previous) => (previous == null ? previous : updater(previous)));
  }, []);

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
    busy,
    error,
    setError,
    reload,
    mutate
  };
}
