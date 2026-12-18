
using System.Text.Json.Serialization;

namespace CurrencyConverter.Core.Models;

public class CbrDailyResponse
{
    [JsonPropertyName("Date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("PreviousDate")]
    public DateTime PreviousDate { get; set; }

    [JsonPropertyName("PreviousURL")]
    public string PreviousURL { get; set; } = string.Empty;

    [JsonPropertyName("Timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("Valute")]
    public Dictionary<string, CbrCurrency> Valute { get; set; } = new();
}
