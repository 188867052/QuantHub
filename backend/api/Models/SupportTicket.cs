namespace QuantHub.Api.Models;

public sealed class SupportTicket
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public TicketType Type { get; set; }
    public required string Subject { get; set; }
    public required string Message { get; set; }
    public string? Market { get; set; }
    public string? Symbols { get; set; }
    public string? Frequency { get; set; }
    public DateOnly? DateFrom { get; set; }
    public DateOnly? DateTo { get; set; }
    public string? RequestedFields { get; set; }
    public TicketStatus Status { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
