using MoviesLog.Application.DTOs;
using MoviesLog.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.Interfaces
{
    public interface IWatchlistService
    {
        Task<OperationResult<List<WatchlistDto>>> GetByUserAsync(int userId);
        Task<OperationResult<WatchlistDto>> AddAsync(int userId, int movieId);
        Task<OperationResult<bool>> DeleteAsync(int id);
    }
}
