using Microsoft.Extensions.Logging;
using RpiHealthApp.Logic.Managers;
using RpiHealthApp.Presentation.Pages;
using RpiHealthApp.Presentation.ViewModels;
using Shiny;
using SkiaSharp.Views.Maui.Controls.Hosting;

namespace RpiHealthApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseShiny()
                .UseSkiaSharp(true)
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddBluetoothLE();
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<RpiDevice>();
            builder.Services.AddSingleton<ConnectionService>();
            builder.Services.AddSingleton<DataCollecterService>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<IntroViewModel>();

            builder.Services.AddTransient<HistoryPage>();
            builder.Services.AddSingleton<HistoryViewModel>();
            builder.Services.AddTransient<RegularChartPage>();

            builder.Services.AddTransient<ConnectionPage>();
            builder.Services.AddTransient<ConnectionViewModel>();

            builder.Services.AddTransient<LiveChartPage>();
            builder.Services.AddTransient<LiveChartViewModel>();



#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
