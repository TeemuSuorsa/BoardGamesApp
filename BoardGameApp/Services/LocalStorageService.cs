using BoardGameApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BoardGameApp.Services
{
    internal class LocalStorageService
    {

        private readonly string _fileName = "bordgames.json";
        private readonly string _filePath;

        public LocalStorageService()
        {
           _filePath = Path.Combine(FileSystem.AppDataDirectory, _fileName);

           
        }

        public async Task SaveGamesAsync(List<BoardGame> games)
        {
            var json = JsonSerializer.Serialize(games, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<List<BoardGame>> LoadGamesAsync()
        {
            if (!File.Exists(_filePath))
            {     
                return new List<BoardGame>();
            }
            var json = await File.ReadAllTextAsync(_filePath);
            var loadedGames = JsonSerializer.Deserialize<List<BoardGame>>(json);

            return loadedGames ?? new List<BoardGame>();
        }
    }
}
