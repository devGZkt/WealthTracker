public class Asset
{
    public required int Id { get; set; }
    public required string Ticker { get; set; }
    public required string Name { get; set; }
    public string? Type { get; set; }
    public string? Currency { get; set; }
    public required decimal Quantity { get; set; }
}
