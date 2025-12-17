using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BoardGameApp.Models;

namespace BoardGameApp.Services
{
    public interface IBoardGameService
    {
        Task<List<BoardGame>> GetBoardGameAsync();
        Task<BoardGame?> GetBoardGameByIdAsync(string id);
        Task<bool> AddBoardGameAsync(BoardGame boardGame);
     
        Task<bool> DeleteBoardGameAsync(string id);
    }
}
