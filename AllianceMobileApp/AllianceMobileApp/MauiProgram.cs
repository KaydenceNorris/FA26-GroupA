using AllianceMobileApp.Utility;
using AllianceMobileApp.ViewModel;
using AllianceMobileApp.Views;
using CommunityToolkit.Maui;
using CommunityToolkit.Mvvm;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;
using ZXing.Net.Maui.Controls;

namespace AllianceMobileApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseBarcodeReader()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Authentication -------------
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/User/Login";
                options.Cookie.HttpOnly = true;
                options.SlidingExpiration = false;   // cookie ends when the token ends
            });
            //Http Handling ---------------
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<AuthHandler>(); builder.Services.AddHttpClient<Utility.IInventoryService, Utility.InventoryService>(client =>
            {
                client.BaseAddress = new Uri(DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:7170" : "https://localhost:7170");
            }).AddHttpMessageHandler<AuthHandler>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddTransient<Login>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<BarcodeScanIn>();
            builder.Services.AddTransient<ItemDetails>();
            builder.Services.AddTransient<ItemDetailsViewModel>();
            return builder.Build();
        }
    }
}
