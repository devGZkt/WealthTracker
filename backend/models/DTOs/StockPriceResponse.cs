using System.Text.Json.Serialization;

public class StockPriceResponse
{
    [JsonPropertyName("c")]
    public decimal CurrentPrice { get; set; }

    [JsonPropertyName("h")]
    public decimal HighPriceOfTheDay { get; set; }

    [JsonPropertyName("l")]
    public decimal LowPriceOfTheDay { get; set; }

    [JsonPropertyName("o")]
    public decimal OpenPriceOfTheDay { get; set; }

    [JsonPropertyName("pc")]
    public decimal PreviousClosePrice { get; set; }
}
