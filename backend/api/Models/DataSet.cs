namespace QuantHub.Api.Models;

public sealed class DataSet
{
    public required string Slug { get; set; }
    public required string Name { get; set; }
    public required string Market { get; set; }
    public required string Frequency { get; set; }
    public required string Description { get; set; }
    public required string FieldsJson { get; set; }
    public DateOnly CoverageStart { get; set; }
    public DateOnly UpdatedOn { get; set; }
    public long RecordCount { get; set; }
}
