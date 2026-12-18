
namespace CurrencyConverter.Core.Models;

public class CurrencyRateDto
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal Nominal { get; set; }

    public decimal Value { get; set; }

    public decimal Rate => Value / Nominal;
}
