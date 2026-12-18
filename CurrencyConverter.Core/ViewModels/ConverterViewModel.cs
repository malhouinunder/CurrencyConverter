
using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Core.Models;

namespace CurrencyConverter.Core.ViewModels;

public partial class ConverterViewModel : ObservableObject
{
    private readonly ICurrencyRatesService _ratesService;

    private bool _isUpdating;

    private bool _hasLoadedRates;

    [ObservableProperty]
    private ObservableCollection<CurrencyRateDto> currencies = new();

    [ObservableProperty]
    private CurrencyRateDto? fromCurrency;

    [ObservableProperty]
    private CurrencyRateDto? toCurrency;

    [ObservableProperty]
    private string amountFrom = "1";

    [ObservableProperty]
    private string amountTo = "1";

    [ObservableProperty]
    private DateTime selectedDate = DateTime.Today;

    [ObservableProperty]
    private DateTime actualDate;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public ConverterViewModel(ICurrencyRatesService ratesService)
    {
        _ratesService = ratesService;
    }

    [RelayCommand]
    private async Task LoadRatesAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Загрузка курсов...";

            var result = await _ratesService.GetRatesAsync(
                DateOnly.FromDateTime(SelectedDate));

            Currencies.Clear();

            foreach (var currency in result.Rates)
                Currencies.Add(currency);

            ActualDate = result.Date;

            FromCurrency = Currencies.FirstOrDefault(
                c => c.Code == "USD");

            ToCurrency = Currencies.FirstOrDefault(
                c => c.Code == "RUB");

            StatusMessage = ActualDate.Date == SelectedDate.Date
                ? $"Курсы на {ActualDate:dd.MM.yyyy}"
                : $"Курсы на {ActualDate:dd.MM.yyyy} (ближайшая предыдущая дата)";

            _hasLoadedRates = true;

            ConvertFrom();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка загрузки: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    partial void OnAmountFromChanged(string value)
    {
        if (!_isUpdating)
            ConvertFrom();
    }

    partial void OnAmountToChanged(string value)
    {
        if (!_isUpdating)
            ConvertTo();
    }

    partial void OnFromCurrencyChanged(CurrencyRateDto? value)
    {
        ConvertFrom();
    }

    partial void OnToCurrencyChanged(CurrencyRateDto? value)
    {
        ConvertFrom();
    }

    private void ConvertFrom()
    {
        if (FromCurrency == null || ToCurrency == null)
            return;

        if (!decimal.TryParse(
            AmountFrom,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal amount))
            return;

        decimal result = amount * FromCurrency.Rate / ToCurrency.Rate;

        _isUpdating = true;

        AmountTo = result.ToString(
            "0.########",
            CultureInfo.CurrentCulture);

        _isUpdating = false;
    }

    private void ConvertTo()
    {
        if (FromCurrency == null || ToCurrency == null)
            return;

        if (!decimal.TryParse(
            AmountTo,
            NumberStyles.Number,
            CultureInfo.CurrentCulture,
            out decimal amount))
            return;

        decimal result = amount * ToCurrency.Rate / FromCurrency.Rate;

        _isUpdating = true;

        AmountFrom = result.ToString(
            "0.########",
            CultureInfo.CurrentCulture);

        _isUpdating = false;
    }

    partial void OnSelectedDateChanged(DateTime value)
    {
        if (_hasLoadedRates && !IsBusy)
            LoadRatesCommand.Execute(null);
    }
}
