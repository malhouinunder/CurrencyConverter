
using CurrencyConverter.Core.ViewModels;

namespace CurrencyConverter.App.Views;

public partial class MainPage : ContentPage
{
    private readonly ConverterViewModel _viewModel;

    public MainPage(ConverterViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_viewModel.Currencies.Count == 0)
            await _viewModel.LoadRatesCommand.ExecuteAsync(null);
    }
}
