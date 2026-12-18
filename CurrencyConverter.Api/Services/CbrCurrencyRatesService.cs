
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Core.Models;

namespace CurrencyConverter.Api.Services;

public class CbrCurrencyRatesService : ICurrencyRatesService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;

    public CbrCurrencyRatesService(
        HttpClient httpClient,
        IMemoryCache cache)
    {
        _httpClient = httpClient;
        _cache = cache;
    }

    public async Task<CurrencyRatesDto> GetRatesAsync(
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        for (int i = 0; i < 365; i++)
        {
            DateOnly currentDate = date.AddDays(-i);
            string cacheKey = $"rates_{currentDate:yyyy-MM-dd}";

            if (_cache.TryGetValue(
                cacheKey, out CurrencyRatesDto? cached))
            {
                return cached!;
            }

            string url =
                $"https://www.cbr-xml-daily.ru/archive/" +
                $"{currentDate:yyyy'/'MM'/'dd}/daily_json.js";

            using var response = await _httpClient.GetAsync(
                url, cancellationToken);

            Console.WriteLine(
                $"CBR: {url}, Status: {(int)response.StatusCode}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                continue;

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync(
                cancellationToken);

            var data = JsonSerializer.Deserialize<CbrDailyResponse>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (data?.Valute == null || data.Valute.Count == 0)
            {
                Console.WriteLine("CBR: Валюты отсутствуют в JSON.");
                continue;
            }

            var result = new CurrencyRatesDto
            {
                Date = DateOnly.FromDateTime(data.Date).ToDateTime(
                    TimeOnly.MinValue),

                Rates = new List<CurrencyRateDto>
                {
                    new()
                    {
                        Code = "RUB",
                        Name = "Российский рубль",
                        Nominal = 1,
                        Value = 1
                    }
                }
            };

            foreach (var item in data.Valute)
            {
                result.Rates.Add(new CurrencyRateDto
                {
                    Code = item.Key,
                    Name = item.Value.Name,
                    Nominal = item.Value.Nominal,
                    Value = item.Value.Value
                });
            }

            _cache.Set(
                cacheKey,
                result,
                TimeSpan.FromDays(30));

            Console.WriteLine(
                $"CBR: Успешно получено валют: {result.Rates.Count}");

            return result;
        }

        throw new InvalidOperationException(
            "Не удалось найти курс валют за последний год.");
    }
}
