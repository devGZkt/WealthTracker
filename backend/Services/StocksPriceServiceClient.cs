using Microsoft.AspNetCore.WebUtilities;

public class StockPriceServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    //Passes apiKey for api request and the httpClient that handles the request
    public StockPriceServiceClient(HttpClient httpClient, string apiKey)
    {
        _httpClient = httpClient;
        _apiKey = !string.IsNullOrWhiteSpace(apiKey) ? apiKey : throw new ArgumentNullException(nameof(apiKey));
    }

    //Takes the ticker from stock/etf for the request and returns object with all values
    public async Task<StockPriceResponse?> GetStockPrice(string ticker)
    {
        string endpoint = "api/v1/quote";

        //Stores value in Dictionary for QuerryHelpers
        var queryParams = new Dictionary<string, string?>
        {
          { "symbol", ticker },
          { "token", _apiKey}
        };

        //Merges the url with querry parameters for the api request
        string requestUrl = QueryHelpers.AddQueryString(endpoint, queryParams);

        //Returns object with current value for given ticker
        return await _httpClient.GetFromJsonAsync<StockPriceResponse>(requestUrl);
    }
}
