using BoardGameApp.ViewModels;

namespace BoardGameApp.Views;

public partial class AddGamePage : ContentPage
{
    public AddGamePage(AddGameViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

 
}