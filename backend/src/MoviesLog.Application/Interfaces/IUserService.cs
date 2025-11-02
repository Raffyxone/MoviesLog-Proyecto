using MoviesLog.Application.DTOs;
using MoviesLog.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.Interfaces
{
    public interface IUserService
    {
        Task<OperationResult<UserDto>> RegisterAsync(string username, string email, string password, string role = "Usuario");
        Task<(bool Success, string Message, UserDto? Data)> AuthenticateAsync(string email, string password);
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<(bool Success, string Message, UserDto? Data)> UpdateAsync(int id, UserDto dto);
        Task<(bool Success, string Message)> DeleteAsync(int id);
    }
}
