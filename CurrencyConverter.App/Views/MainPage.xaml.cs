
using CurrencyConverter.App.Services;
using CurrencyConverter.Core.ViewModels;

namespace CurrencyConverter.App.Views;

public partial class MainPage : ContentPage
{
    private readonly ConverterViewModel _viewModel;
    private readonly ApiProcessService _apiProcessService;
    private bool _initialized;

    public MainPage(
        ConverterViewModel viewModel,
        ApiProcessService apiProcessService)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _apiProcessService = apiProcessService;

        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_initialized)
            return;

        _initialized = true;

        try
        {
            await _apiProcessService.StartAsync();
            await _viewModel.LoadRatesCommand.ExecuteAsync(null);
        }
        catch (Exception ex)
        {
            _viewModel.StatusMessage =
                $"Не удалось запустить сервер: {ex.Message}";
        }
    }
}
