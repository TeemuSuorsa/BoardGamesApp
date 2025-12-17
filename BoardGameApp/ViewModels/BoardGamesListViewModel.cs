using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BoardGameApp.Models;
using BoardGameApp.Services;
using BoardGameApp.Views;

namespace BoardGameApp.ViewModels
{
    public partial class GamesListViewModel : BaseViewModel
    {
        private readonly IBoardGameService _boardGameService;

       
        [ObservableProperty]
        private ObservableCollection<BoardGame> games = new();

        public GamesListViewModel(IBoardGameService boardGameService)
        {
            _boardGameService = boardGameService;
            Title = "Lautapelikokoelma";
        }

        [RelayCommand]
        private async Task LoadGames()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                //haetaan pelit
                var list = await _boardGameService.GetBoardGameAsync();

            
                System.Diagnostics.Debug.WriteLine($"[ViewModel] Haettiin {list.Count} peliä. Päivitetään lista.");

                games.Clear();
                foreach (var boardGame in list)
                {
                    games.Add(boardGame);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ViewModel] VIRHE: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
        //siirtyminen eri ikkunoiden välillä
        [RelayCommand]
        private async Task GoToDetails(BoardGame boardGame)
        {
            if (boardGame == null) return;
            await Shell.Current.GoToAsync(nameof(GameDetailPage),
                new Dictionary<string, object> { { "GameId", boardGame.Id } });
        }

        [RelayCommand]
        private async Task GoToAdd()
        {
            await Shell.Current.GoToAsync(nameof(AddGamePage));
        }

        [RelayCommand]
        private async Task GoToAbout()
        {
            await Shell.Current.GoToAsync(nameof(InfoPage));
        }
    }
}