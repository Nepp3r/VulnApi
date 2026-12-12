using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using VulnAPI.Application.DTOs.Watchlists;
using VulnAPI.Application.Interfaces;

namespace VulnAPI.Application.Services.Watchlists
{
    public class WatchlistService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IVulnApiDbContext _dbContext;
        public async Task<WatchlistItemDto> GetWatchlistItemAsync(Guid userId, int movieId)
        {
            
        }
        public async Task<List<WatchlistItemDto>> GetUserWatchListAsync(Guid userId)
        {

        }
        public async Task AddToUserWatchList(Guid userId, WatchlistItemDto watchlistItemData)
        {

        }
        public async Task DeleteFromUserWatchList(Guid userId, int movieId)
        {

        }
    }
}
