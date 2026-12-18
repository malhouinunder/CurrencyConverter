
using System.Text.Json.Serialization;

namespace CurrencyConverter.Core.Models;

public class CbrCurrency
{
    [JsonPropertyName("ID")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("NumCode")]
    public string NumCode { get; set; } = string.Empty;

    [JsonPropertyName("CharCode")]
    public string CharCode { get; set; } = string.Empty;

    [JsonPropertyName("Nominal")]
    public int Nominal { get; set; }

    [JsonPropertyName("Name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("Value")]
    public decimal Value { get; set; }

    [JsonPropertyName("Previous")]
    public decimal Previous { get; set; }

    // Стоимость одной единицы валюты в рублях
    [JsonIgnore]
    public decimal Rate => Value / Nominal;
}
