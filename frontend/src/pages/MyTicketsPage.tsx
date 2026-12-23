import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "../app-context";
import { SectionLabel } from "../site-layout";
import { useMyTickets } from "../hooks/use-my-tickets";
import { formatTime } from "../lib/format";
import { TicketStatus } from "../lib/enums";
import { TICKET_STATUS_LABELS, TICKET_TYPE_LABELS } from "../lib/tickets";
import { SsoLoginLink } from "../components/sso-login-link";

const statusTone = (status: string) => status === TicketStatus.Resolved || status === TicketStatus.Closed
  ? "done"
  : status === TicketStatus.InProgress ? "doing" : "open";

const STATUS_ICON = {
  open: "◷",
  doing: "◐",
  done: "✓"
};

const PAGE_SIZE = 5;

/** 会员中心「我的工单」：展示当前账户提交的全部客服/定制数据工单。 */
export default function MyTicketsPage() {
  const { accountEmail, isAuthenticated } = useAuth();
  const query = useMyTickets(accountEmail ?? null, isAuthenticated);
  const tickets = query.data ?? [];
  const [search, setSearch] = useState("");
  const [requestedPage, setRequestedPage] = useState(1);

  const filteredTickets = useMemo(() => {
    const keyword = search.trim().toLowerCase();
    if (!keyword) return tickets;
    return tickets.filter((ticket) => [
      `#${ticket.id}`,
      ticket.subject,
      ticket.message,
      TICKET_TYPE_LABELS[ticket.type] ?? ticket.type,
      TICKET_STATUS_LABELS[ticket.status] ?? ticket.status
    ].some((value) => String(value ?? "").toLowerCase().includes(keyword)));
  }, [tickets, search]);

  const totalPages = Math.max(1, Math.ceil(filteredTickets.length / PAGE_SIZE));
  const page = Math.min(requestedPage, totalPages);
  const pagedTickets = filteredTickets.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE);

  useEffect(() => setRequestedPage(1), [search]);

  const activeCount = tickets.filter((ticket) =>
    ticket.status === TicketStatus.Submitted || ticket.status === TicketStatus.InProgress).length;
  const doneCount = tickets.length - activeCount;

  if (!isAuthenticated) {
    return <main className="member-page tickets-page">
      <SectionLabel>MEMBER CENTER · TICKETS</SectionLabel>
      <h1>我的工单</h1>
      <div className="empty-state orders-guest">登录后可查看工单记录。<SsoLoginLink className="sso-link-button" next="/my-tickets">去登录 ↗</SsoLoginLink></div>
    </main>;
  }

  return <main className="member-page tickets-page">
    <header className="tickets-head">
      <div>
        <SectionLabel>MEMBER CENTER · TICKETS</SectionLabel>
        <h1>我的工单</h1>
        <p className="orders-lead">查看你提交的客服工单与定制数据需求，以及当前处理状态。</p>
      </div>
      <Link className="button button-outline tickets-new" to="/support">提交新工单 <span>↗</span></Link>
    </header>

    {query.isLoading && <div className="ticket-skeleton" aria-label="正在加载工单">
      <div /><div /><div />
    </div>}
    {query.isError && <div className="inline-error" role="alert">{(query.error as Error)?.message ?? "工单加载失败。"}</div>}

    {!query.isLoading && !query.isError && <>
      <div className="ticket-summary">
        <div className="ticket-summary-item">
          <span className="ticket-summary-label">全部工单</span>
          <strong>{tickets.length}</strong>
        </div>
        <div className="ticket-summary-item">
          <span className="ticket-summary-label">处理中</span>
          <strong className="tone-doing">{activeCount}</strong>
        </div>
        <div className="ticket-summary-item">
          <span className="ticket-summary-label">已完成</span>
          <strong className="tone-done">{doneCount}</strong>
        </div>
        <div className="ticket-summary-item ticket-summary-cta">
          <span>需要更多帮助？</span>
          <Link to="/support">联系客服 ↗</Link>
        </div>
      </div>

      {tickets.length === 0 ? <div className="ticket-empty-state">
        <div className="ticket-empty-icon" aria-hidden="true">✦</div>
        <h2>还没有工单</h2>
        <p>提交客服咨询或定制数据需求后，处理进度会显示在这里。</p>
        <Link className="button button-lime" to="/support">去提交工单 <span>↗</span></Link>
      </div> : <>
        <div className="tickets-toolbar">
          <label className="tickets-search">
            <span aria-hidden="true">⌕</span>
            <input type="search" value={search} onChange={(event) => setSearch(event.target.value)}
              placeholder="搜索工单号、标题、内容或状态…" aria-label="搜索工单" />
          </label>
          <span className="tickets-result-count" aria-live="polite">
            共 {filteredTickets.length} 条{search.trim() ? "匹配结果" : "工单"}
          </span>
        </div>

        {filteredTickets.length === 0 ? <div className="ticket-empty-state tickets-no-result">
          <div className="ticket-empty-icon" aria-hidden="true">⌕</div>
          <h2>没有匹配的工单</h2>
          <p>试试其他关键词，或清空搜索条件查看全部工单。</p>
          <button type="button" className="button button-outline" onClick={() => setSearch("")}>清空搜索</button>
        </div> : <>
          <div className="member-ticket-list">
            {pagedTickets.map((ticket) => {
              const tone = statusTone(ticket.status);
              return <article className={`member-ticket-item ticket-tone-${tone}`} key={ticket.id}>
                <div className="ticket-card-head">
                  <div className="ticket-card-id">
                    <span className="ticket-id-hash">{`#${ticket.id}`}</span>
                    <span className="ticket-type-tag">{TICKET_TYPE_LABELS[ticket.type] ?? ticket.type}</span>
                  </div>
                  <span className={`ticket-status-badge badge-${tone}`}>
                    <span aria-hidden="true">{STATUS_ICON[tone]}</span>
                    {TICKET_STATUS_LABELS[ticket.status] ?? ticket.status}
                  </span>
                </div>
                <h3>{ticket.subject}</h3>
                <p className="ticket-card-message">{ticket.message}</p>
                <div className="ticket-card-foot">
                  <span className="ticket-card-timeline">
                    <span className="timeline-dot" aria-hidden="true" />
                    提交于 <time dateTime={ticket.createdAtUtc}>{formatTime(ticket.createdAtUtc)}</time>
                  </span>
                  <span className="ticket-card-hint">客服将通过站内消息跟进</span>
                </div>
              </article>;
            })}
          </div>

          <div className="tickets-pagination">
            <span>第 {page} / {totalPages} 页 · 每页 {PAGE_SIZE} 条</span>
            <div className="tickets-pagination-controls">
              <button type="button" disabled={page <= 1} onClick={() => setRequestedPage(page - 1)}>← 上一页</button>
              <button type="button" disabled={page >= totalPages} onClick={() => setRequestedPage(page + 1)}>下一页 →</button>
            </div>
          </div>
        </>}
      </>}
    </>}
  </main>;
}
