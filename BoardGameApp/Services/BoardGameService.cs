using BoardGameApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BoardGameApp.Services
{


    public class BoardGameService : IBoardGameService
    {
        private List<BoardGame> _boardGames = new();
        private bool _isInitialized = false;

        private readonly string _sampleFileName = "bordgames.json";
        private readonly LocalStorageService _storageService;

        public BoardGameService()
        {
            _storageService = new LocalStorageService();
        }

        private async Task InitializeAsync()
        {
            if (_isInitialized) return;


            List<BoardGame> baseGames = new();
            List<BoardGame> userGames = new();

            // LAdataan aina aluksi .json
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync(_sampleFileName);
                using var reader = new StreamReader(stream);
                var json = await reader.ReadToEndAsync();

                baseGames = JsonSerializer.Deserialize<List<BoardGame>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                    ?? new List<BoardGame>();

               
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Virhe pelien latauksessa: {ex.Message}");
            }

            //ladataan apissa tallennetut ja yhdistetään
            userGames = await _storageService.LoadGamesAsync();
            
            _boardGames = new List<BoardGame>(baseGames);

            foreach (var game in userGames)
            {
                if (!_boardGames.Any(existing => existing.Id == game.Id))
                {
                    _boardGames.Add(game);
                }
            }

            await _storageService.SaveGamesAsync(_boardGames);

            _isInitialized = true;
        }

        public async Task<List<BoardGame>> GetBoardGameAsync()
        {
            await InitializeAsync();
            return new List<BoardGame>(_boardGames);
        }

        public async Task<BoardGame?> GetBoardGameByIdAsync(string id)
        {
            await InitializeAsync();
            return _boardGames.FirstOrDefault(g => g.Id == id);
        }

        public async Task<bool> AddBoardGameAsync(BoardGame game)
        {
            await InitializeAsync();

            // Varmistetaan ID
            if (string.IsNullOrWhiteSpace(game.Id))
                game.Id = Guid.NewGuid().ToString();

            _boardGames.Add(game);
            await _storageService.SaveGamesAsync(_boardGames);
            return true;
        }

        public async Task<bool> DeleteBoardGameAsync(string id)
        {
            await InitializeAsync();
            var game = _boardGames.FirstOrDefault(g => g.Id == id);

            if (game != null)
            {
                _boardGames.Remove(game);
                await _storageService.SaveGamesAsync(_boardGames);
                return true;
            }
            return false;
        }
    }
}


