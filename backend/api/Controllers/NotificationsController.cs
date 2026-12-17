using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuantFold.Api.Data;

namespace QuantFold.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
public sealed class NotificationsController(AppDbContext db) : ControllerBase
{
    private const int MaxItems = 50;

    [HttpGet]
    [ProducesResponseType<NotificationListResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<NotificationListResponse>> GetMine(
        [FromQuery] int take = 20,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var limit = Math.Clamp(take, 1, MaxItems);
        var items = await db.Notifications.AsNoTracking()
            .Where(item => item.UserId == userId)
            .OrderByDescending(item => item.Id)
            .Take(limit)
            .Select(item => new NotificationResponse(
                item.Id,
                item.Kind,
                item.Title,
                item.Message,
                item.LinkUrl,
                item.IsRead,
                item.CreatedAtUtc,
                item.ReadAtUtc))
            .ToListAsync(cancellationToken);
        var unreadCount = await db.Notifications
            .CountAsync(item => item.UserId == userId && !item.IsRead, cancellationToken);
        return Ok(new NotificationListResponse(unreadCount, items));
    }

    [HttpPost("{id:int}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkRead(int id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var updated = await db.Notifications
            .Where(item => item.Id == id && item.UserId == userId && !item.IsRead)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.IsRead, true)
                .SetProperty(item => item.ReadAtUtc, DateTimeOffset.UtcNow), cancellationToken);
        if (updated == 0 &&
            !await db.Notifications.AnyAsync(item => item.Id == id && item.UserId == userId, cancellationToken))
            return NotFound();
        return NoContent();
    }

    [HttpPost("read-all")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> MarkAllRead(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        await db.Notifications
            .Where(item => item.UserId == userId && !item.IsRead)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.IsRead, true)
                .SetProperty(item => item.ReadAtUtc, DateTimeOffset.UtcNow), cancellationToken);
        return NoContent();
    }

    private bool TryGetUserId(out int userId)
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}

/// <summary>A single notification shown in the header bell.</summary>
public sealed record NotificationResponse(
    int Id,
    string Kind,
    string Title,
    string Message,
    string? LinkUrl,
    bool IsRead,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? ReadAtUtc);

/// <summary>Notification feed with the current unread badge count.</summary>
public sealed record NotificationListResponse(
    int UnreadCount,
    IReadOnlyList<NotificationResponse> Items);
