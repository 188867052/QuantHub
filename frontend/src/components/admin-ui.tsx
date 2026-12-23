// 后台页面共用 UI 组件：分页、搜索、统计卡、提示条、权限提示与弹窗。
import type { ChangeEvent, FormEvent, ReactNode } from "react";
import { Link } from "react-router-dom";
import { PAGE_SIZE_OPTIONS } from "../lib/format";
import { SectionLabel } from "../site-layout";
import { SsoLoginLink } from "./sso-login-link";

export interface PageSizeSelectProps {
  value: number;
  onChange: (size: number) => void;
  options?: number[];
  disabled?: boolean;
  suffix?: string;
  className?: string;
}

export function PageSizeSelect({ value, onChange, options = PAGE_SIZE_OPTIONS, disabled = false, suffix = "", className = "admin-page-size" }: PageSizeSelectProps) {
  return <label className={className}>每页
    <select value={value} disabled={disabled} onChange={(event: ChangeEvent<HTMLSelectElement>) => onChange(Number(event.target.value))}>
      {options.map((size) => <option value={size} key={size}>{size}{suffix}</option>)}
    </select>
  </label>;
}

export interface AdminPaginationProps {
  info: ReactNode;
  page: number;
  totalPages: number;
  busy?: boolean;
  onPageChange: (page: number) => void;
  pageSize?: number;
  onPageSizeChange?: (size: number) => void;
  pageSizeOptions?: number[];
  pageSizeSuffix?: string;
  hideControls?: boolean;
  pageSizeInControls?: boolean;
  className?: string;
  children?: ReactNode;
}

export function AdminPagination({
  info,
  page,
  totalPages,
  busy = false,
  onPageChange,
  pageSize,
  onPageSizeChange,
  pageSizeOptions = PAGE_SIZE_OPTIONS,
  pageSizeSuffix = "",
  hideControls = false,
  pageSizeInControls = false,
  className = "",
  children
}: AdminPaginationProps) {
  const go = (next: number) => onPageChange(Math.min(totalPages, Math.max(1, next)));
  const sizeSelect = pageSize != null && onPageSizeChange
    ? <PageSizeSelect value={pageSize} onChange={onPageSizeChange}
        options={pageSizeOptions} suffix={pageSizeSuffix} disabled={busy} />
    : null;
  return <div className={`admin-pagination${className ? ` ${className}` : ""}`}>
    <span className="admin-pagination-info">{info}</span>
    {!pageSizeInControls && sizeSelect}
    {children}
    {!hideControls && <div className="admin-pagination-controls">
      {pageSizeInControls && sizeSelect}
      <button type="button" className="button button-outline" onClick={() => go(page - 1)} disabled={page <= 1 || busy}>上一页</button>
      <button type="button" className="button button-outline" onClick={() => go(page + 1)} disabled={page >= totalPages || busy}>下一页</button>
    </div>}
  </div>;
}

export interface AdminSearchFormProps {
  value: string;
  onChange: (value: string) => void;
  onSubmit: (value: string) => void;
  placeholder?: string;
  busy?: boolean;
  buttonLabel?: string;
  inputLabel?: string;
  children?: ReactNode;
}

export function AdminSearchForm({ value, onChange, onSubmit, placeholder, busy = false, buttonLabel = "搜索", inputLabel, children }: AdminSearchFormProps) {
  const submit = (event: FormEvent<HTMLFormElement>) => { event.preventDefault(); onSubmit((value ?? "").trim()); };
  return <form className="orders-admin-search" onSubmit={submit}>
    <input type="search" value={value} onChange={(event: ChangeEvent<HTMLInputElement>) => onChange(event.target.value)}
      placeholder={placeholder} aria-label={inputLabel ?? placeholder} />
    <button type="submit" className="button button-outline" disabled={busy}>{buttonLabel}</button>
    {children}
  </form>;
}

export interface StatCardItem {
  label: string;
  value: ReactNode;
  valueClassName?: string;
}

export function StatCards({ items, className = "" }: { items: StatCardItem[]; className?: string }) {
  return <div className={`orders-admin-stats${className ? ` ${className}` : ""}`}>
    {items.map((item) => <div className="stat-card" key={item.label}>
      <span>{item.label}</span>
      <strong className={item.valueClassName}>{item.value}</strong>
    </div>)}
  </div>;
}

/** 上下架开关：商品管理与价格管理共用同一套标记与文案。 */
export function PriceSwitch({ checked, onChange, disabled = false }: {
  checked: boolean;
  onChange: (event: ChangeEvent<HTMLInputElement>) => void;
  disabled?: boolean;
}) {
  return <label className="price-switch">
    <input type="checkbox" role="switch" checked={checked} disabled={disabled} onChange={onChange} />
    <span>{checked ? "上架" : "下架"}</span>
  </label>;
}

/** 后台页面统一的标题区：眉标 + 标题 + 说明 + 可选返回链接。 */
export function AdminHeading({ eyebrow, title, description, backTo = "/admin", backLabel = "返回管理后台", className = "admin-heading" }: {
  eyebrow: ReactNode;
  title: ReactNode;
  description: ReactNode;
  backTo?: string | null;
  backLabel?: string;
  className?: string;
}) {
  return <div className={className}>
    <SectionLabel>{eyebrow}</SectionLabel>
    <h1>{title}</h1>
    <p>{description}</p>
    {backTo && <p className="orders-admin-back"><Link to={backTo}>← {backLabel}</Link></p>}
  </div>;
}

export function AdminFeedback({ error, notice, children }: {
  error?: ReactNode;
  notice?: ReactNode;
  children?: ReactNode;
}) {
  return <>
    {error && <div className="inline-error admin-feedback">{error}</div>}
    {notice && <div className="success-message admin-feedback">{notice}</div>}
    {children}
  </>;
}

export function AdminPermissionNotice({ signedIn, allowed, feature = "", deniedText, signInText }: {
  signedIn: boolean;
  allowed: boolean;
  feature?: string;
  deniedText?: ReactNode;
  signInText?: ReactNode;
}) {
  if (!signedIn) return <div className="admin-message">{signInText ?? <>请先<SsoLoginLink className="sso-link-button">登录</SsoLoginLink>后访问{feature}。</>}</div>;
  if (!allowed) return <div className="admin-message">{deniedText ?? `当前账户没有${feature}权限。如需开通，请联系管理员。`}</div>;
  return null;
}

/**
 * 危险操作的确认弹窗（清空日志、重置统计等）：统一图标、遮罩点击、错误位与按钮。
 * summary 为可选的「范围 -> 值」行，warning 为可选的补充说明。
 */
export interface AdminConfirmDialogProps {
  open: boolean;
  title: ReactNode;
  description?: ReactNode;
  summary?: { label: ReactNode; value: ReactNode };
  warning?: ReactNode;
  error?: ReactNode;
  busy?: boolean;
  confirmLabel?: string;
  cancelLabel?: string;
  busyLabel?: string;
  titleId?: string;
  onConfirm: () => void;
  onCancel: () => void;
}

export function AdminConfirmDialog({
  open, title, description, summary, warning, error,
  busy = false, confirmLabel = "确认", cancelLabel = "取消", busyLabel,
  titleId = "admin-confirm-title", onConfirm, onCancel
}: AdminConfirmDialogProps) {
  if (!open) return null;
  return <div className="modal-backdrop log-clear-backdrop" onClick={() => { if (!busy) onCancel(); }}>
    <section className="offer-modal log-clear-modal" role="dialog" aria-modal="true" aria-labelledby={titleId}
      onClick={(event) => event.stopPropagation()}>
      <div className="log-clear-icon" aria-hidden="true">
        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round">
          <path d="M4 7h16M10 11v6M14 11v6M5 7l1 14h12l1-14M9 7V4h6v3" />
        </svg>
      </div>
      <h2 id={titleId}>{title}</h2>
      {description && <p className="log-clear-description">{description}</p>}
      {summary && <div className="log-clear-summary">
        <span>{summary.label}</span>
        <strong>{summary.value}</strong>
      </div>}
      {warning && <p className="log-clear-warning">{warning}</p>}
      {error && <div className="inline-error log-clear-error">{error}</div>}
      <div className="log-clear-actions">
        <button type="button" className="button button-outline" onClick={onCancel} disabled={busy}>{cancelLabel}</button>
        <button type="button" className="button log-clear-confirm" onClick={onConfirm} disabled={busy}>
          {busy ? (busyLabel ?? "处理中…") : confirmLabel}
        </button>
      </div>
    </section>
  </div>;
}

/** 面板标题的折叠开关：图标、aria 属性与旋转动画统一封装，供多个后台面板复用。 */
export function CollapseToggle({ collapsed, onToggle, label }: {
  collapsed: boolean;
  onToggle: () => void;
  label: string;
}) {
  return <button type="button" className="sync-collapse-toggle" onClick={onToggle}
    aria-expanded={!collapsed} aria-label={`${collapsed ? "展开" : "折叠"}${label}`}
    title={collapsed ? "展开" : "折叠"}>
    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <path d="m6 9 6 6 6-6" />
    </svg>
  </button>;
}

export function AdminModal({ title, onClose, children, className = "", bodyClassName = "", headActions }: {
  title: ReactNode;
  onClose: () => void;
  children?: ReactNode;
  className?: string;
  bodyClassName?: string;
  headActions?: ReactNode;
}) {
  return <div className="modal-backdrop" onClick={onClose}>
    <div className={`offer-modal${className ? ` ${className}` : ""}`} role="dialog" aria-modal="true"
      onClick={(event) => event.stopPropagation()}>
      <div className="offer-modal-head">
        <strong>{title}</strong>
        <div className="modal-head-actions">
          {headActions}
          <button type="button" className="modal-close" onClick={onClose} aria-label="关闭">×</button>
        </div>
      </div>
      <div className={`offer-modal-body${bodyClassName ? ` ${bodyClassName}` : ""}`}>{children}</div>
    </div>
  </div>;
}
