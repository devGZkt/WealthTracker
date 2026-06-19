using Microsoft.AspNetCore.WebUtilities;
using System.Text.Json.Nodes;

public class CryptoPriceServiceClient
{
    private readonly HttpClient _httpClient;

    public CryptoPriceServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CryptoPriceResponse?> GetCryptoPrice(string ticker)
    {
        var tickerLowerCase = ticker.ToLower();
        var endpoint = "api/v3/simple/price";

        var querryParam = new Dictionary<string, string?>
        {
          { "vs_currencies", "usd"},
          { "ids", tickerLowerCase }
        };

        var requestUrl = QueryHelpers.AddQueryString(endpoint, querryParam);


        // var responseApi = await _httpClient.GetFromJsonAsync<CryptoPriceResponse>(requestUrl);
        var httpReponse = await _httpClient.GetAsync(requestUrl);

        if (!httpReponse.IsSuccessStatusCode)
        {
            return null;
        }

        var jsonString = await httpReponse.Content.ReadAsStringAsync();
        var jsonDoc = JsonNode.Parse(jsonString);

        if (jsonDoc?[tickerLowerCase]?["usd"] == null)
        {
            return null;
        }

        var price = jsonDoc[tickerLowerCase]["usd"].GetValue<decimal>();

        return new CryptoPriceResponse
        {
            CurrentPrice = price
        };
    }
}
