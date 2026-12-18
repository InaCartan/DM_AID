// ** BismiIllah Ar-Rahmaan Ar-Raheem ** \\

using DM_Aid.Services.Interfaces;
using DM_Aid.Services;
using DM_Aid.Config;

using DM_Aid.ViewModel.Navigationbar;
using DM_Aid.ViewModel.Auth;

using DM_Aid.View.Navigationbar;
using DM_Aid.View.Donation;
using DM_Aid.View.Auth;


using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using DM_Aid.ViewModel.Donation;



namespace DM_Aid
{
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
            
            
            // configure Supabase
            var url = SupabaseConfig.SUPABASE_URL;
            var key = SupabaseConfig.SUPABASE_KEY;

            builder.Services.AddSingleton(provider =>
            {
                return new Supabase.Client(url, key);
            });


            // ViewModels
            builder.Services.AddTransient<CampaignTabViewModel>();
            builder.Services.AddTransient<DonationViewModel>();

            builder.Services.AddSingleton<HomeViewModel>();
            builder.Services.AddSingleton<CampaignViewModel>();


            builder.Services.AddTransient<AuthViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();

            // Views
            builder.Services.AddTransient<CampaignTabPage>();
            builder.Services.AddTransient<DonationPage>();


            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<SignupPage>();

            builder.Services.AddSingleton<AppShell>();
            
            
            builder.Services.AddSingleton<HomePage>();
            builder.Services.AddSingleton<CampaignPage>();
            builder.Services.AddSingleton<ProfilePage>();




            // Services
            builder.Services.AddSingleton<IDataService, DataService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<IStartupService, StartupService>();
            builder.Services.AddSingleton<INavigationService, NavigationService>();





#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
