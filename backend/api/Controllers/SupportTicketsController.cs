using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;
using QuantFold.Api.Models;
using QuantFold.Api.Security;

namespace QuantFold.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/support-tickets")]
public sealed class SupportTicketsController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    [RequirePermission("tickets.create")]
    [ProducesResponseType<SupportTicketResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SupportTicketResponse>> Create(
        CreateSupportTicketRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();
        if (request.Type is not ("CustomData" or "Support"))
            return BadRequest(new { message = "工单类型无效。" });
        if (request.DateFrom.HasValue && request.DateTo.HasValue && request.DateFrom > request.DateTo)
            return BadRequest(new { message = "开始日期不能晚于结束日期。" });
        if (request.Type == "CustomData" &&
            (string.IsNullOrWhiteSpace(request.Market) || string.IsNullOrWhiteSpace(request.Frequency)))
            return BadRequest(new { message = "定制数据工单需要填写市场和数据频率。" });

        var ticket = new SupportTicket
        {
            UserId = userId,
            Type = request.Type,
            Subject = request.Subject.Trim(),
            Message = request.Message.Trim(),
            Market = NullIfWhiteSpace(request.Market),
            Symbols = NullIfWhiteSpace(request.Symbols),
            Frequency = NullIfWhiteSpace(request.Frequency),
            DateFrom = request.DateFrom,
            DateTo = request.DateTo,
            RequestedFields = NullIfWhiteSpace(request.RequestedFields),
            Status = "Submitted",
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        db.SupportTickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        db.Notifications.Add(new Notification
        {
            UserId = userId,
            Kind = "Support",
            Title = ticket.Type == "CustomData" ? "定制数据需求已提交" : "客服工单已提交",
            Message = $"工单 #{ticket.Id}「{ticket.Subject}」已提交，处理进展会通过通知告知你。",
            LinkUrl = ticket.Type == "CustomData" ? "/custom-data" : "/support",
            CreatedAtUtc = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);

        var response = ToResponse(ticket);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, response);
    }

    [HttpGet("mine")]
    [RequirePermission("tickets.read.mine")]
    [ProducesResponseType<IReadOnlyList<SupportTicketResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<SupportTicketResponse>>> GetMine(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var tickets = await db.SupportTickets.AsNoTracking()
            .Where(ticket => ticket.UserId == userId)
            .OrderByDescending(ticket => ticket.Id)
            .Select(ticket => new SupportTicketResponse(
                ticket.Id,
                ticket.Type,
                ticket.Subject,
                ticket.Message,
                ticket.Market,
                ticket.Symbols,
                ticket.Frequency,
                ticket.DateFrom,
                ticket.DateTo,
                ticket.RequestedFields,
                ticket.Status,
                ticket.CreatedAtUtc))
            .ToListAsync(cancellationToken);
        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    [RequirePermission("tickets.read.mine")]
    [ProducesResponseType<SupportTicketResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SupportTicketResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var ticket = await db.SupportTickets.AsNoTracking()
            .Where(item => item.Id == id && item.UserId == userId)
            .Select(item => new SupportTicketResponse(
                item.Id,
                item.Type,
                item.Subject,
                item.Message,
                item.Market,
                item.Symbols,
                item.Frequency,
                item.DateFrom,
                item.DateTo,
                item.RequestedFields,
                item.Status,
                item.CreatedAtUtc))
            .SingleOrDefaultAsync(cancellationToken);
        return ticket is null ? NotFound() : Ok(ticket);
    }

    private bool TryGetUserId(out int userId)
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);

    private static string? NullIfWhiteSpace(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static SupportTicketResponse ToResponse(SupportTicket ticket)
        => new(
            ticket.Id,
            ticket.Type,
            ticket.Subject,
            ticket.Message,
            ticket.Market,
            ticket.Symbols,
            ticket.Frequency,
            ticket.DateFrom,
            ticket.DateTo,
            ticket.RequestedFields,
            ticket.Status,
            ticket.CreatedAtUtc);
}

/// <summary>Payload for creating a custom data request or support ticket.</summary>
public sealed record CreateSupportTicketRequest
{
    /// <summary>Ticket type: CustomData or Support.</summary>
    [Required, MaxLength(32)]
    public required string Type { get; init; }

    /// <summary>Short title describing the request.</summary>
    [Required, MinLength(3), MaxLength(120)]
    public required string Subject { get; init; }

    /// <summary>Detailed description for customer support.</summary>
    [Required, MinLength(5), MaxLength(4000)]
    public required string Message { get; init; }

    /// <summary>Market or asset class requested for custom data.</summary>
    [MaxLength(80)]
    public string? Market { get; init; }

    /// <summary>Requested ticker symbols, separated by commas or new lines.</summary>
    [MaxLength(1000)]
    public string? Symbols { get; init; }

    /// <summary>Requested data frequency.</summary>
    [MaxLength(80)]
    public string? Frequency { get; init; }

    /// <summary>Requested start date, if applicable.</summary>
    public DateOnly? DateFrom { get; init; }

    /// <summary>Requested end date, if applicable.</summary>
    public DateOnly? DateTo { get; init; }

    /// <summary>Requested data fields.</summary>
    [MaxLength(1000)]
    public string? RequestedFields { get; init; }
}

/// <summary>Support ticket details visible to its owner.</summary>
public sealed record SupportTicketResponse(
    int Id,
    string Type,
    string Subject,
    string Message,
    string? Market,
    string? Symbols,
    string? Frequency,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    string? RequestedFields,
    string Status,
    DateTimeOffset CreatedAtUtc);
