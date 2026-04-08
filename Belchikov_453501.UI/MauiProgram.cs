using System.Reflection;
using Belchikov_453501.Application;
using Belchikov_453501.Domain.Abstractions;
using Belchikov_453501.FileAccess.Services;
using Belchikov_453501.Persistense;
using Belchikov_453501.Persistense.Data;
using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;


namespace Belchikov_453501.UI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        const string settingsStream = "Belchikov_453501.UI.appsettings.json";
        
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("fontawesome.ttf", "FontAwesome");
            });
            
        var a = Assembly.GetExecutingAssembly();
        using var stream = a.GetManifestResourceStream(settingsStream);
        if (stream != null) builder.Configuration.AddJsonStream(stream);

        var connStr = builder.Configuration
            .GetConnectionString("SqliteConnection");
        var dataDirectory = FileSystem.Current.AppDataDirectory + "/";
        if (connStr != null) connStr = string.Format(connStr, dataDirectory);
        
        //Console.WriteLine($"DB_PATH_FOR_RIDER: {dataDirectory}SushiSets.db");
        
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connStr)
            .Options;
        
        builder.Services
            .AddSingleton<IImageService>
                (new ImageService(FileSystem.Current.AppDataDirectory)) // можно было было бы и в FileAcсess внести это подклчение но не хотел подключать туда пакет и связь 
            .AddPersistence(options)
            .AddApplication()
            .RegisterPages()
            .RegisterViewModel();

        DbInitializer.Initialize(builder.Services.BuildServiceProvider())
            .Wait();
        

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}