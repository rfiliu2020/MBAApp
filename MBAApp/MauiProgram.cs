using CommunityToolkit.Maui;
using MBAApp.ViewModels;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Toolkit.Hosting;

namespace MBAApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureSyncfusionToolkit()
                .ConfigureMauiHandlers(handlers =>
                {
#if IOS || MACCATALYST
    				handlers.AddHandler<Microsoft.Maui.Controls.CollectionView, Microsoft.Maui.Controls.Handlers.Items2.CollectionViewHandler2>();
#endif
                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("OpenSans-Bold.ttf", "OpenSansBold");
                    fonts.AddFont("SegoeUI-Semibold.ttf", "SegoeSemibold");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
                    fonts.AddFont("FluentSystemIcons-Regular.ttf", FluentUI.FontFamily);
                });
            // Configurar handlers de plataforma
            ConfigurePlatformHandlers();

#if DEBUG
            builder.Logging.AddDebug();
    		builder.Services.AddLogging(configure => configure.AddDebug());
#endif

            builder.Services.AddSingleton<ProjectRepository>();
            builder.Services.AddSingleton<TaskRepository>();
            builder.Services.AddSingleton<CategoryRepository>();
            builder.Services.AddSingleton<TagRepository>();
            builder.Services.AddSingleton<SeedDataService>();
            builder.Services.AddSingleton<ModalErrorHandler>();
            builder.Services.AddSingleton<MainPageModel>();
            builder.Services.AddSingleton<ProjectListPageModel>();
            builder.Services.AddSingleton<ManageMetaPageModel>();

            builder.Services.AddTransientWithShellRoute<ProjectDetailPage, ProjectDetailPageModel>("project");
            builder.Services.AddTransientWithShellRoute<TaskDetailPage, TaskDetailPageModel>("task");

            //Registrar los viewmodels
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddSingleton<LoginPageViewModel>();

            // Registrar servicios
            builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
            builder.Services.AddSingleton<INavigationService, NavigationService>();
            builder.Services.AddSingleton<Services.ISecureStorage, MauiSecureStorage>();

            // Register HttpClient with base address
            builder.Services.AddHttpClient<AuthenticationService>(client =>
            {
                client.BaseAddress = new Uri("https://your-api-endpoint.com");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            //builder.Services.AddSingleton<ClientesService>();
            //builder.Services.AddSingleton<ProductosService>();
            //builder.Services.AddSingleton<InventarioService>();

            return builder.Build();
        }

        private static void ConfigurePlatformHandlers()
        {
#if ANDROID
            Microsoft.Maui.Handlers.WindowHandler.Mapper.AppendToMapping("SplashBackground", (handler, view) =>
            {
                // Acceder a la Activity
                var activity = handler.PlatformView as Android.App.Activity;
                if (activity?.Window != null)
                {
                    // Establecer color de fondo
                    activity.Window.SetBackgroundDrawable(
                        new Android.Graphics.Drawables.ColorDrawable(
                            Android.Graphics.Color.ParseColor("#1976D2")
                        )
                    );
                }
            });
#elif IOS || MACCATALYST
            Microsoft.Maui.Handlers.WindowHandler.Mapper.AppendToMapping("SplashBackground", (handler, view) =>
            {
                if (handler.PlatformView is UIKit.UIWindow window)
                {
                    window.BackgroundColor = UIKit.UIColor.FromRGB(25, 118, 210); // #1976D2
                }
            });
#endif
        }


    }
}
