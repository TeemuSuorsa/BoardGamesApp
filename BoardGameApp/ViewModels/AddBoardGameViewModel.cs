using BoardGameApp.Models;
using BoardGameApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BoardGameApp.ViewModels
{
    public partial class AddGameViewModel : BaseViewModel
    {
        private readonly IBoardGameService _boardGameService;

        [ObservableProperty] private string name;
        [ObservableProperty] private string designer;
        [ObservableProperty] private string playerCount;
        [ObservableProperty] private int rating = 0;
        [ObservableProperty] private int complexity = 0;
        [ObservableProperty] private string photoPath;

        public AddGameViewModel(IBoardGameService boardGameService)
        {
            _boardGameService = boardGameService;
            Title = "Lisää uusi peli";
        }

       

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;

            var newGame = new BoardGame
            {
                Name = Name,
                Designer = Designer,
                PlayerCount = PlayerCount,
                Rating = Rating,
                Complexity = Complexity,
                ImageUrl = PhotoPath
            }; 

            await _boardGameService.AddBoardGameAsync(newGame);
            await Shell.Current.DisplayAlert("Valmis", $"{Name} lisätty!", "OK");
            await Shell.Current.GoToAsync("..");
        }
    }
}
