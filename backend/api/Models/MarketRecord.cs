namespace QuantHub.Api.Models;

public sealed class MarketRecord
{
    public long Id { get; set; }
    public required string DataSetSlug { get; set; }
    public required string Symbol { get; set; }
    public DateOnly TradeDate { get; set; }
    public decimal Open { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Close { get; set; }
    public long Volume { get; set; }
    public decimal Amount { get; set; }
}
