using Belchikov_453501.Application;
using Belchikov_453501.Persistense;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;


namespace Belchikov_453501.UI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
        builder.Services
            .AddPersistence()
            .AddApplication()
            .RegisterPages()
            .RegisterViewModel();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}