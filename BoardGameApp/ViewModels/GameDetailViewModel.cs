using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BoardGameApp.Models;
using BoardGameApp.Services;

namespace BoardGameApp.ViewModels
{
    [QueryProperty(nameof(GameId), "GameId")]
    public partial class GameDetailViewModel : BaseViewModel
    {
        private readonly IBoardGameService _boardGameService;

        [ObservableProperty] private string gameId;
        [ObservableProperty] private BoardGame game;

        public GameDetailViewModel(IBoardGameService boardGameService)
        {
            _boardGameService = boardGameService;
        }

        partial void OnGameIdChanged(string value)
        {
            LoadGameCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadGame()
        {
            if (!string.IsNullOrEmpty(GameId))
                Game = await _boardGameService.GetBoardGameByIdAsync(GameId);
        }

        [RelayCommand]
        private async Task DeleteGame()
        {
            bool confirm = await Shell.Current.DisplayAlert("Poista", "Poistetaanko peli?", "Kyllä", "Ei");
            if (confirm)
            {
                await _boardGameService.DeleteBoardGameAsync(Game.Id);
                await Shell.Current.GoToAsync("..");
            }
        }
    }
}
