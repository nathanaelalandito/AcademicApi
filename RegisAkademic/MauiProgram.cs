using Microsoft.Extensions.Logging;
using RegisAkademic.Services;

namespace RegisAkademic
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            builder.Services.AddScoped(sp =>
            {
#if ANDROID
                var apiUrl = "http://10.0.2.2:5189/";
#else
                var apiUrl = "https://localhost:7102/";
#endif

                return new HttpClient
                {
                    BaseAddress = new Uri(apiUrl)
                };
            });

            builder.Services.AddSingleton<UserSessionService>();
            builder.Services.AddSingleton<ConnectivityService>();
            builder.Services.AddSingleton<GeolocationService>();
            builder.Services.AddSingleton<LocalStorageService>();
            builder.Services.AddScoped<PerwalianApiService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}