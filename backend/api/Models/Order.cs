namespace QuantFold.Api.Models;

/// <summary>A demo order. No payment is collected; status only records that the order was placed.</summary>
public sealed class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public required string OrderNo { get; set; }
    public required string Status { get; set; }
    public decimal ListAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}

public sealed class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public required string OfferId { get; set; }
    public required string Name { get; set; }
    public required string Kind { get; set; }
    public decimal Price { get; set; }
}
