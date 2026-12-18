
using System.Net.Http.Json;
using CurrencyConverter.Core.Models;
using CurrencyConverter.Core.Interfaces;

namespace CurrencyConverter.App.Services;

public class CurrencyApiService : ICurrencyRatesService
{
    private readonly HttpClient _httpClient;

    public CurrencyApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CurrencyRatesDto> GetRatesAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        string url = $"api/Rates?date={date:yyyy-MM-dd}";

        var result = await _httpClient.GetFromJsonAsync<CurrencyRatesDto>(
            url,
            cancellationToken);

        return result ?? throw new InvalidOperationException(
            "Сервер вернул пустой ответ.");
    }
}
