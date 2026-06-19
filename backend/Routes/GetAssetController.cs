using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.models;

[Route("api/[controller]")]
[ApiController]
public class GetAssetController : ControllerBase
{
    private readonly WealthTrackerDbContext _db;
    private readonly StockPriceServiceClient _stockPriceService;
    private readonly CryptoPriceServiceClient _cryptoPriceService;

    public GetAssetController(WealthTrackerDbContext db, StockPriceServiceClient stockPriceServiceClient, CryptoPriceServiceClient cryptoPriceServiceClient)
    {
        _db = db;
        _stockPriceService = stockPriceServiceClient;
        _cryptoPriceService = cryptoPriceServiceClient;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsset()
    {
        // Gets all assets from db
        var allAssets = await _db.Assets.ToListAsync();

        // Creates a dto object sorted by asset type
        var dto = new AssetOverviewDto
        {
            Stocks = allAssets.Where(a => a.Type == "STOCK")
              .Select(x => new AssetItemDto { Ticker = x.Ticker, Quantity = x.Quantity }).ToList(),
            Cryptos = allAssets.Where(a => a.Type == "CRYPTO")
              .Select(x => new AssetItemDto { Ticker = x.Ticker, Quantity = x.Quantity }).ToList(),
            FixedAssets = allAssets.Where(a => a.Type == "FIXEDASSET")
              .Select(x => new AssetItemDto { Ticker = x.Ticker, Quantity = x.Quantity }).ToList()
        };

        // Sends request for each Stock/ETF found in db and caluclates price
        decimal totalStocksValue = 0;
        foreach (var stock in dto.Stocks)
        {
            var priceResponse = await _stockPriceService.GetStockPrice(stock.Ticker);

            if (priceResponse != null)
            {
                // Calculates value of stock item and multiplies with quantity
                totalStocksValue += stock.Quantity * priceResponse.CurrentPrice;
            }
        }

        decimal TotalCryptoValue = 0;
        foreach (var crypto in dto.Cryptos)
        {
            var priceResponse = await _cryptoPriceService.GetCryptoPrice(crypto.Ticker);
            Console.WriteLine(priceResponse.CurrentPrice);
            Console.WriteLine(crypto.Quantity);

            if (priceResponse != null)
            {
                // Calculates value of stock item and multiplies with quantity
                TotalCryptoValue += crypto.Quantity * priceResponse.CurrentPrice;
            }
        }

        // Adds values to the object
        dto.TotalStocksValue = totalStocksValue;
        dto.TotalCryptoValue = TotalCryptoValue;

        dto.TotalAssetsValue = dto.TotalStocksValue + dto.TotalCryptoValue + dto.TotalFixedAssetsValue;
        return Ok(dto);
    }
}
