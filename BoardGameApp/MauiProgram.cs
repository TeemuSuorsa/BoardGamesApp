using Microsoft.Extensions.Logging;
using BoardGameApp.Services;
using BoardGameApp.ViewModels;
using BoardGameApp.Views;

namespace BoardGameApp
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

            // Palvelut
            builder.Services.AddSingleton<IBoardGameService, BoardGameService>();

            // Sivut ja ViewModelit
            builder.Services.AddTransient<GamesListViewModel>();
            builder.Services.AddTransient<GamesListPage>();

            builder.Services.AddTransient<GameDetailViewModel>();
            builder.Services.AddTransient<GameDetailPage>();

            builder.Services.AddTransient<AddGameViewModel>();
            builder.Services.AddTransient<AddGamePage>();

            // Uusi sivu ei välttämättä tarvitse omaa ViewModelia jos on staattinen
            builder.Services.AddTransient<InfoPage>();

            return builder.Build();
        }
    }
}