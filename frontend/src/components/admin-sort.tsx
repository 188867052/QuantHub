// 后台列表页共用的排序能力：排序状态、可点击表头与「排序 / 顺序」下拉。
// 此前 API 日志、Release 记录、网盘链接三个页面各写了一份 sortLabel / changeSort / sortHeader。
import { useCallback, useRef, useState } from "react";

const SORT_DIRECTIONS: string[][] = [["desc", "降序 ↓"], ["asc", "升序 ↑"]];

export interface UseAdminSortOptions {
  fields: string[][];
  defaultDirections?: Record<string, string>;
  initialField?: string;
  initialDirection?: string;
  resetPage?: () => void;
}

/**
 * 排序状态与表头渲染。
 * @param fields 排序字段白名单 [value, label][]，第一个字段同时作为兜底展示名。
 * @param defaultDirections 每个字段切换时的默认方向（未指定按升序）。
 * @param resetPage 排序变化后回到第 1 页；若调用时还没拿到列表的 setPage，可用 bindPageReset 稍后注入。
 */
export function useAdminSort({ fields, defaultDirections = {}, initialField = "time", initialDirection = "desc", resetPage }: UseAdminSortOptions) {
  const [sortBy, setSortBy] = useState(initialField);
  const [sortDir, setSortDir] = useState(initialDirection);

  // 排序状态要被 useAdminList 的 filters 使用，因此可能先于 setPage 产生；
  // 这里用 ref 持有重置函数，回调触发时再取最新值。
  const resetRef = useRef(resetPage);
  // 只覆盖显式传入的值，避免渲染时把 bindPageReset 注入的函数清空。
  if (resetPage) resetRef.current = resetPage;
  const reset = useCallback(() => resetRef.current?.(), []);
  const bindPageReset = useCallback((fn) => { resetRef.current = fn; }, []);

  const applyField = useCallback((field) => {
    setSortBy(field);
    setSortDir(defaultDirections[field] ?? "asc");
    reset();
  }, [defaultDirections, reset]);

  const applyDirection = useCallback((direction) => {
    setSortDir(direction);
    reset();
  }, [reset]);

  // 不改页码的升降序切换：部分页面（如网盘链接）只有「升序 / 降序」按钮，保持原行为。
  const toggleDirection = useCallback(() => {
    setSortDir((direction) => (direction === "asc" ? "desc" : "asc"));
  }, []);

  // 点表头：同一列切换升降序，换列则用该字段的默认方向。
  const toggleSort = useCallback((field) => {
    if (field === sortBy) {
      setSortDir((direction) => (direction === "asc" ? "desc" : "asc"));
      reset();
    } else {
      applyField(field);
    }
  }, [sortBy, applyField, reset]);

  const sortLabel = `${fields.find(([value]) => value === sortBy)?.[1] ?? fields[0]?.[1] ?? ""}${sortDir === "asc" ? "升序" : "降序"}`;

  const sortHeader = (field, label, sortTitle = label) => {
    const active = sortBy === field;
    return <th key={field} className="log-sort-head" aria-sort={active ? (sortDir === "asc" ? "ascending" : "descending") : "none"}>
      <button type="button" className={`log-sort${active ? " log-sort-active" : ""}`}
        onClick={() => toggleSort(field)} title={`按${sortTitle}排序`}>
        {label}<span className="log-sort-arrow" aria-hidden="true">{active ? (sortDir === "asc" ? "↑" : "↓") : "↕"}</span>
      </button>
    </th>;
  };

  return {
    sortBy, sortDir, sortLabel, sortHeader,
    changeField: applyField, changeDirection: applyDirection, toggleDirection, bindPageReset
  };
}

/** 「排序字段 + 排序方向」两个下拉，API 日志与 Release 记录页共用。 */
export function AdminSortSelects({ fields, sortBy, sortDir, onFieldChange, onDirectionChange }: {
  fields: string[][];
  sortBy: string;
  sortDir: string;
  onFieldChange: (value: string) => void;
  onDirectionChange: (value: string) => void;
}) {
  return <>
    <label className="logs-filter">排序
      <select className="logs-sort-field" value={sortBy}
        onChange={(event) => onFieldChange(event.target.value)} aria-label="排序字段">
        {fields.map(([value, label]) => <option value={value} key={value}>{label}</option>)}
      </select>
    </label>
    <label className="logs-filter">顺序
      <select className="logs-sort-dir" value={sortDir}
        onChange={(event) => onDirectionChange(event.target.value)} aria-label="排序方向">
        {SORT_DIRECTIONS.map(([value, label]) => <option value={value} key={value}>{label}</option>)}
      </select>
    </label>
  </>;
}
