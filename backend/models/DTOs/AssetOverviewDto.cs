namespace backend.models;

public class AssetOverviewDto
{
    public List<AssetItemDto> Stocks { get; set; } = new();
    public List<AssetItemDto> Cryptos { get; set; } = new();
    public List<AssetItemDto> FixedAssets { get; set; } = new();

    public decimal TotalStocksValue { get; set; }
    public decimal TotalCryptoValue { get; set; }
    public decimal TotalFixedAssetsValue { get; set; }

    public decimal TotalAssetsValue { get; set; }
}
