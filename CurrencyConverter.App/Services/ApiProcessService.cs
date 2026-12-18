
using System.Diagnostics;
using System.Net.Http;

namespace CurrencyConverter.App.Services;

public class ApiProcessService : IDisposable
{
    private Process? _apiProcess;
    private readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("http://127.0.0.1:5070/")
    };

    public async Task StartAsync()
    {
        if (_apiProcess is null || _apiProcess.HasExited)
        {
            string apiPath = Path.Combine(
                AppContext.BaseDirectory,
                "Api",
                "CurrencyConverter.Api.exe");

            if (!File.Exists(apiPath))
            {
                throw new FileNotFoundException(
                    "Не найден исполняемый файл Web API.",
                    apiPath);
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = apiPath,
                WorkingDirectory = Path.GetDirectoryName(apiPath)!,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            _apiProcess = Process.Start(startInfo)
                ?? throw new InvalidOperationException(
                    "Не удалось запустить Web API.");
        }

        // Ждём, пока API начнёт принимать запросы.
        for (int i = 0; i < 30; i++)
        {
            try
            {
                var response = await _httpClient.GetAsync("health");

                if (response.IsSuccessStatusCode)
                    return;
            }
            catch (HttpRequestException)
            {
                // Сервер ещё запускается.
            }

            await Task.Delay(500);
        }

        throw new TimeoutException(
            "Web API не запустился за 15 секунд.");
    }

    public void Dispose()
    {
        if (_apiProcess is not null)
        {
            try
            {
                if (!_apiProcess.HasExited)
                {
                    _apiProcess.Kill(entireProcessTree: true);
                    _apiProcess.WaitForExit(3000);
                }
            }
            catch (InvalidOperationException)
            {
                // Процесс уже завершился.
            }

            _apiProcess.Dispose();
            _apiProcess = null;
        }

        _httpClient.Dispose();
    }
}
