using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://127.0.0.1:5070");

builder.Services.AddMemoryCache();

builder.Services.AddHttpClient<ICurrencyRatesService,
    CbrCurrencyRatesService>(client =>
    {
        client.BaseAddress =
            new Uri("https://www.cbr-xml-daily.ru/");

        client.Timeout = TimeSpan.FromSeconds(15);
    });

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () => Results.Ok("API is running"));

app.Run();
