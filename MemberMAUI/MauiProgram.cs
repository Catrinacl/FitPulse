using MemberMAUI.Services;
using Microsoft.Extensions.Logging;

namespace MemberMAUI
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

            builder.Services.AddSingleton<FitPulseApiService>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<ClassesPage>();
            builder.Services.AddTransient<MyBookingsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}