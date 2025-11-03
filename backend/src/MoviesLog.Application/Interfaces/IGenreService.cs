using MoviesLog.Application.DTOs;
using MoviesLog.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.Interfaces
{
    public interface IGenreService
    {
        Task<OperationResult<List<GenreDto>>> GetAllAsync();
        Task<OperationResult<GenreDto>> CreateAsync(string genreName);
        Task<OperationResult<bool>> DeleteAsync(int id);
    }
}
