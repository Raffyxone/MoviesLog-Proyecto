using MoviesLog.Application.DTOs;
using MoviesLog.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.Interfaces
{
    public interface IHistoryService
    {
        Task<OperationResult<List<HistoryDto>>> GetByUserAsync(int userId);
        Task<OperationResult<HistoryDto>> AddAsync(int userId, int movieId, int rating);
    }
}
