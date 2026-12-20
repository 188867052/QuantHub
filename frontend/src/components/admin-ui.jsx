// 后台页面共用 UI 组件：分页、搜索、统计卡、提示条、权限提示与弹窗。
import { Link } from "react-router-dom";
import { PAGE_SIZE_OPTIONS } from "../lib/format.js";

export function PageSizeSelect({ value, onChange, options = PAGE_SIZE_OPTIONS, disabled = false, suffix = "" }) {
  return <label className="admin-page-size">每页
    <select value={value} disabled={disabled} onChange={(event) => onChange(Number(event.target.value))}>
      {options.map((size) => <option value={size} key={size}>{size}{suffix}</option>)}
    </select>
  </label>;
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
  className = "",
  children
}) {
  const go = (next) => onPageChange(Math.min(totalPages, Math.max(1, next)));
  return <div className={`admin-pagination${className ? ` ${className}` : ""}`}>
    <span className="admin-pagination-info">{info}</span>
    {pageSize != null && onPageSizeChange && <PageSizeSelect value={pageSize} onChange={onPageSizeChange}
      options={pageSizeOptions} suffix={pageSizeSuffix} disabled={busy} />}
    {children}
    {!hideControls && <div className="admin-pagination-controls">
      <button type="button" className="button button-outline" onClick={() => go(page - 1)} disabled={page <= 1 || busy}>上一页</button>
      <button type="button" className="button button-outline" onClick={() => go(page + 1)} disabled={page >= totalPages || busy}>下一页</button>
    </div>}
  </div>;
}

export function AdminSearchForm({ value, onChange, onSubmit, placeholder, busy = false, buttonLabel = "搜索", inputLabel, children }) {
  const submit = (event) => { event.preventDefault(); onSubmit((value ?? "").trim()); };
  return <form className="orders-admin-search" onSubmit={submit}>
    <input type="search" value={value} onChange={(event) => onChange(event.target.value)}
      placeholder={placeholder} aria-label={inputLabel ?? placeholder} />
    <button type="submit" className="button button-outline" disabled={busy}>{buttonLabel}</button>
    {children}
  </form>;
}

export function StatCards({ items, className = "" }) {
  return <div className={`orders-admin-stats${className ? ` ${className}` : ""}`}>
    {items.map((item) => <div className="stat-card" key={item.label}>
      <span>{item.label}</span>
      <strong className={item.valueClassName}>{item.value}</strong>
    </div>)}
  </div>;
}

/** 上下架开关：商品管理与价格管理共用同一套标记与文案。 */
export function PriceSwitch({ checked, onChange, disabled = false }) {
  return <label className="price-switch">
    <input type="checkbox" role="switch" checked={checked} disabled={disabled} onChange={onChange} />
    <span>{checked ? "上架" : "下架"}</span>
  </label>;
}

export function AdminFeedback({ error, notice, children }) {
  return <>
    {error && <div className="inline-error admin-feedback">{error}</div>}
    {notice && <div className="success-message admin-feedback">{notice}</div>}
    {children}
  </>;
}

export function AdminPermissionNotice({ signedIn, allowed, feature = "", deniedText, signInText }) {
  if (!signedIn) return <div className="admin-message">{signInText ?? <>请先<Link to="/login">登录</Link>后访问{feature}。</>}</div>;
  if (!allowed) return <div className="admin-message">{deniedText ?? `当前账户没有${feature}权限。如需开通，请联系管理员。`}</div>;
  return null;
}

export function AdminModal({ title, onClose, children, className = "", bodyClassName = "", headActions }) {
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
