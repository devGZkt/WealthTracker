public class DailyWealth
{
    public required int Id { get; set; }
    public DateTime? Date { get; set; }
    public decimal? TotalWealth { get; set; }
    public decimal? StocksWealth { get; set; }
    public decimal? CryptoWealth { get; set; }
    public decimal? PermanentAssetsWealth { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
