
namespace CurrencyConverter.Core.Models;

public class CurrencyRatesDto
{
    public DateTime Date { get; set; }

    public List<CurrencyRateDto> Rates { get; set; } = new();
}
