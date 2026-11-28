using Microsoft.Extensions.Logging;
using StoreOperations.Mobile.Services;

namespace StoreOperations.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri("http://10.0.2.2:5080/")
        });

        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<ShopService>();
        builder.Services.AddSingleton<ShopLocationService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
