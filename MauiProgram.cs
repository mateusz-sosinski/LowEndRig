using Microsoft.Extensions.Logging;
using LowEndRig.ViewModels;
using LowEndRig.Services;

namespace LowEndRig;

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
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<RigDatabase>();
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<SongRigsViewModel>();
        builder.Services.AddTransient<SzczegolyPage>();
        builder.Services.AddTransient<SzczegolyViewModel>();
        builder.Services.AddTransient<FormularzPage>();
        builder.Services.AddTransient<FormularzViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}