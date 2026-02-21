using Microsoft.Extensions.Logging;

namespace HeatMapApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiMaps();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}