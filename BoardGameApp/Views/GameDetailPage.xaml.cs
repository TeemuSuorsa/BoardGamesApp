using BoardGameApp.ViewModels;

namespace BoardGameApp.Views;

public partial class GameDetailPage : ContentPage
{
    public GameDetailPage(GameDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}