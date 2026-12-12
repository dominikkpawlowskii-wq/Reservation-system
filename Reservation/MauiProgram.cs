namespace Reservation
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .InjectServices()
                .InjectViewModels()
                .InjectPopups();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

        public static MauiAppBuilder InjectViewModels(this MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<RestaurantDetailViewModel>();
            builder.Services.AddTransient<ReservationViewModel>();
            builder.Services.AddSingleton<SummaryViewModel>();
            builder.Services.AddTransient<MyReservationDetailViewModel>();
            builder.Services.AddTransient<PedometrViewModel>();
            builder.Services.AddTransient<ReservationsMyAccoutViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<MyDataViewModel>();

            builder.Services.AddSingleton<SettingViewModel>();
            builder.Services.AddSingleton<AboutViewModel>();
            builder.Services.AddSingleton<TitleViewModel>();

            builder.Services.AddSingleton<ProfilViewModel>();
            builder.Services.AddSingleton<MapViewModel>();
            builder.Services.AddSingleton<SearchViewModel>();

            return builder;
        }

        public static MauiAppBuilder InjectServices(this MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<IGeocoding>(Geocoding.Default);
            builder.Services.AddSingleton<ISecureStorage>(SecureStorage.Default);
            builder.Services.AddSingleton<IConnectivity>(Connectivity.Current);
            builder.Services.AddSingleton<IReservationHttpClient, ReservationHttpClient>();
            builder.Services.AddSingleton<AccountInfo>();
            builder.Services.AddSingleton<IReservationHttpClient, ReservationHttpClient>();
            builder.Services.AddTransient<UserInput>();
            return builder;
        }
        public static MauiAppBuilder InjectPopups(this MauiAppBuilder builder)
        {
            builder.Services.AddTransientPopup<MyDataPopup, PopupViewModel>();
            return builder;
        }
    }
}
