using Microsoft.Extensions.Logging;

namespace ManagerStoreApp_Proiect3_MIP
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddDbContext<Shop.data.ShopDbContext>();
            builder.Services.AddSingleton<Shop.data.UserService>();
            builder.Services.AddSingleton<Shop.data.ProductService>();

            return builder.Build();
        }
    }
}
