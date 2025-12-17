using BoardGameApp.ViewModels;

namespace BoardGameApp.Views;

public partial class GamesListPage : ContentPage
{
    private readonly GamesListViewModel _viewModel;

    public GamesListPage(GamesListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // K‰ynnistet‰‰n tietojen lataus, kun sivu tulee n‰kyviin.
        // T‰m‰ varmistaa, ett‰ lista p‰ivittyy lis‰yksen tai poiston j‰lkeen.
        _viewModel.LoadGamesCommand.Execute(null);
    }
}