using CurrencyConverter.App.Views;

namespace CurrencyConverter.App;

public partial class App : Application
{
    public App(MainPage mainPage)
    {
        InitializeComponent();
        MainPage = mainPage;
    }
}