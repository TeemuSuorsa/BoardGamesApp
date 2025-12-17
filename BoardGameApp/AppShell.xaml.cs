using BoardGameApp.Views;

namespace BoardGameApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(GameDetailPage), typeof(GameDetailPage));
            Routing.RegisterRoute(nameof(AddGamePage), typeof(AddGamePage));
            Routing.RegisterRoute(nameof(InfoPage), typeof(InfoPage));
        }
    }
}