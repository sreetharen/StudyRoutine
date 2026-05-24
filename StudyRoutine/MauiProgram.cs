using Microsoft.Extensions.Logging;
using StudyRoutine.Data;
using Plugin.LocalNotification;

namespace StudyRoutine;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseLocalNotification()
            .ConfigureFonts(fonts =>
            {
                // Keep default fonts just in case, but add our new custom fonts!
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");

                // NEW: Registering Poppins
                fonts.AddFont("Poppins-Regular.ttf", "PoppinsRegular");
                fonts.AddFont("Poppins-Bold.ttf", "PoppinsBold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<TaskDatabase>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<TaskPage>();
        builder.Services.AddTransient<StudyPlannerPage>();
        builder.Services.AddTransient<FocusTimerPage>();
        builder.Services.AddTransient<AboutPage>();

        return builder.Build();
    }
}