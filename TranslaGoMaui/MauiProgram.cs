using Microsoft.Extensions.Logging;
using TranslaGoMaui.Converters;
using TranslaGoMaui.Domain.Services;
using TranslaGoMaui.Domain.Services.Interfaces;
using TranslaGoMaui.Pages;
using TranslaGoMaui.ViewModels;

namespace TranslaGoMaui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp(services => new App(services))
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("Play-Bold.ttf", "PlayBold");
            });

        
        builder.Services.AddHttpClient();
        builder.Services.AddTransient<ITranslationService, TranslationService>();
        builder.Services.AddTransient<IAudioRecordingService, AudioRecordingService>();
        builder.Services.AddTransient<IMainThreadInvoker, MainThreadInvoker>();
        builder.Services.AddTransient<TranslationPage>();
        builder.Services.AddTransient<TranslationViewModel>();
        builder.Services.AddSingleton<InverseBoolConverter>();

        builder.Services.AddHttpClient(GlobalConstants.HttpClient, config => config.BaseAddress = new Uri(GlobalConstants.Base));

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();
        App.Services = app.Services;

        return app;
    }
}