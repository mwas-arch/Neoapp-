using Microsoft.Extensions.Logging;
using StoreOperations.Mobile.Services;
using StoreOperations.Mobile.Models.Submissions;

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
            BaseAddress = new Uri("http://neoapp.runasp.net/")
        });

        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<ShopService>();
        builder.Services.AddSingleton<ShopLocationService>();
        builder.Services.AddSingleton<DailySubmissionDraft>();
        builder.Services.AddSingleton<DailySubmissionService>();
        builder.Services.AddSingleton<StockCountSubmissionService>();
        builder.Services.AddSingleton<StockReplenishmentService>();
        builder.Services.AddSingleton<DispensedWaterService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
