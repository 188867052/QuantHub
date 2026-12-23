using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantHub.Api.Data;
using QuantHub.Api.Infrastructure;
using QuantHub.Api.Models;
using QuantHub.Api.Security;

namespace QuantHub.Api.Controllers;

[ApiController]
[Route("api/admin/tickets")]
public sealed class AdminTicketsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [RequirePermission("tickets.manage")]
    public async Task<ActionResult<ManagedTicketPageResponse>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = Paging.Normalize(page, pageSize);
        var query =
            from ticket in db.SupportTickets.AsNoTracking()
            join user in db.Users.AsNoTracking() on ticket.UserId equals user.Id
            select new { Ticket = ticket, UserEmail = user.Email };

        var paged = await query
            .OrderByDescending(row => row.Ticket.Id)
            .Select(row => new ManagedTicketResponse(
                row.Ticket.Id,
                row.Ticket.UserId,
                row.UserEmail,
                row.Ticket.Type,
                row.Ticket.Subject,
                row.Ticket.Message,
                row.Ticket.Market,
                row.Ticket.Symbols,
                row.Ticket.Frequency,
                row.Ticket.DateFrom,
                row.Ticket.DateTo,
                row.Ticket.RequestedFields,
                row.Ticket.Status,
                row.Ticket.CreatedAtUtc))
            .ToPagedResultAsync(page, pageSize, cancellationToken);
        return Ok(new ManagedTicketPageResponse(paged.Items, paged.Total, paged.Page, paged.PageSize));
    }

    [HttpPatch("{id:int}/status")]
    [RequirePermission("tickets.manage")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateTicketStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<TicketStatus>(request.Status.Trim(), ignoreCase: false, out var status))
            return BadRequest(new { message = "工单状态无效。" });

        var updated = await db.SupportTickets
            .Where(ticket => ticket.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(ticket => ticket.Status, status), cancellationToken);
        return updated == 0 ? NotFound() : NoContent();
    }
}

/// <summary>Support ticket shown to an authorized support agent.</summary>
public sealed record ManagedTicketResponse(
    int Id,
    int UserId,
    string UserEmail,
    TicketType Type,
    string Subject,
    string Message,
    string? Market,
    string? Symbols,
    string? Frequency,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    string? RequestedFields,
    TicketStatus Status,
    DateTimeOffset CreatedAtUtc);

public sealed record ManagedTicketPageResponse(
    IReadOnlyList<ManagedTicketResponse> Items,
    int Total,
    int Page,
    int PageSize);

/// <summary>Payload for updating a support ticket status.</summary>
public sealed record UpdateTicketStatusRequest
{
    [Required, MaxLength(24)]
    public required string Status { get; init; }
}
