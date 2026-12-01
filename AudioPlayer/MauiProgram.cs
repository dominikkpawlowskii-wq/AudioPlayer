using AudioPlayer.Interfaces;
using AudioPlayer.Services;

namespace AudioPlayer
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitMediaElement(isAndroidForegroundServiceEnabled: false)
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.InjectObjectClasses();
            builder.InjectObjectClassesServices();
            builder.InjectObjectClassesViewModels();
            return builder.Build();
        }

        public static MauiAppBuilder InjectObjectClasses(this MauiAppBuilder mauiAppBuilder)
        {
            return mauiAppBuilder;
        }
        public static MauiAppBuilder InjectObjectClassesViewModels(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddSingleton<AudioViewModel>();
            return mauiAppBuilder;
        }
        public static MauiAppBuilder InjectObjectClassesServices(this MauiAppBuilder mauiAppBuilder)
        {
            mauiAppBuilder.Services.AddTransient<IFileAudioService, FileAudioService>();
            return mauiAppBuilder;
        }
    }
}
