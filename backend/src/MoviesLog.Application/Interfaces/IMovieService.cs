using MoviesLog.Application.DTOs;
using MoviesLog.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.Interfaces
{
    public interface IMovieService
    {
        Task<OperationResult<List<MovieDto>>> GetAllAsync(string? title, int? genreId);
        Task<OperationResult<MovieDto>> GetByIdAsync(int id);
        Task<OperationResult<MovieDto>> CreateAsync(MovieDto dto);
        Task<OperationResult<MovieDto>> UpdateAsync(MovieDto dto);
        Task<OperationResult<bool>> DeleteAsync(int id);
    }
}
