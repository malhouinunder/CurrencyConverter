
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Core.Models;
using CurrencyConverter.Core.ViewModels;
using System.Globalization;
using System.Net.Http;

namespace CurrencyConverter.Tests.ViewModels;

public class ConverterViewModelTests
{
    private readonly FakeCurrencyRatesService _service;
    private readonly ConverterViewModel _viewModel;

    public ConverterViewModelTests()
    {
        _service = new FakeCurrencyRatesService();
        _viewModel = new ConverterViewModel(_service);
    }

    private class FakeCurrencyRatesService : ICurrencyRatesService
    {
        public DateOnly? RequestedDate { get; private set; }

        public Task<CurrencyRatesDto> GetRatesAsync(
            DateOnly date,
            CancellationToken cancellationToken = default)
        {
            RequestedDate = date;

            return Task.FromResult(new CurrencyRatesDto
            {
                Date = date.ToDateTime(TimeOnly.MinValue),
                Rates = new List<CurrencyRateDto>
                {
                    new()
                    {
                        Code = "USD",
                        Name = "Доллар США",
                        Nominal = 1,
                        Value = 80
                    },
                    new()
                    {
                        Code = "RUB",
                        Name = "Российский рубль",
                        Nominal = 1,
                        Value = 1
                    },
                    new()
                    {
                        Code = "EUR",
                        Name = "Евро",
                        Nominal = 1,
                        Value = 100
                    }
                }
            });
        }
    }

    private class FailingCurrencyRatesService : ICurrencyRatesService
    {
        public Task<CurrencyRatesDto> GetRatesAsync(
            DateOnly date,
            CancellationToken cancellationToken = default)
        {
            throw new HttpRequestException("Сервер недоступен");
        }
    }

    private CurrencyRateDto GetCurrency(string code)
    {
        return _viewModel.Currencies.First(c => c.Code == code);
    }

    [Fact]
    public async Task LoadRates_ShouldConvertUsdToRub()
    {
        await _viewModel.LoadRatesCommand.ExecuteAsync(null);

        Assert.Equal("USD", _viewModel.FromCurrency?.Code);
        Assert.Equal("RUB", _viewModel.ToCurrency?.Code);
        Assert.Equal("80", _viewModel.AmountTo);
    }

    [Fact]
    public async Task ChangingAmountTo_ShouldConvertRubToUsd()
    {
        await _viewModel.LoadRatesCommand.ExecuteAsync(null);

        _viewModel.AmountTo = "160";

        Assert.Equal("2", _viewModel.AmountFrom);
    }

    [Fact]
    public async Task ChangingCurrency_ShouldRecalculateAmount()
    {
        await _viewModel.LoadRatesCommand.ExecuteAsync(null);

        _viewModel.ToCurrency = GetCurrency("EUR");

        Assert.Equal(
            0.8m,
            decimal.Parse(_viewModel.AmountTo, CultureInfo.CurrentCulture)
        );
    }

    [Fact]
    public async Task ChangingFromCurrency_ShouldRecalculateAmount()
    {
        await _viewModel.LoadRatesCommand.ExecuteAsync(null);

        _viewModel.FromCurrency = GetCurrency("EUR");

        Assert.Equal("100", _viewModel.AmountTo);
    }

    [Fact]
    public async Task ChangingSelectedDate_ShouldRequestRatesForNewDate()
    {
        await _viewModel.LoadRatesCommand.ExecuteAsync(null);

        var newDate = new DateTime(2026, 12, 15);

        _viewModel.SelectedDate = newDate;

        await Task.Delay(100);

        Assert.Equal(
            DateOnly.FromDateTime(newDate),
            _service.RequestedDate);
    }

    [Fact]
    public async Task LoadRates_ShouldHandleError()
    {
        var failingService = new FailingCurrencyRatesService();
        var viewModel = new ConverterViewModel(failingService);

        await viewModel.LoadRatesCommand.ExecuteAsync(null);

        Assert.Contains("Ошибка загрузки:", viewModel.StatusMessage);
        Assert.False(viewModel.IsBusy);
    }
}
