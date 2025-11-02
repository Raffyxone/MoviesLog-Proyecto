using Microsoft.EntityFrameworkCore;
using MoviesLog.Application.DTOs;
using MoviesLog.Application.Interfaces;
using MoviesLog.Domain.Common;
using MoviesLog.Domain.Entities;
using MoviesLog.Infrastructure.Context;
using MoviesLog.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoviesLog.Application.Services
{
    public class UserService : IUserService
    {
        private readonly UserRepository _userRepository;
        private readonly MoviesLogContext _context;

        public UserService(UserRepository userRepository, MoviesLogContext context)
        {
            _userRepository = userRepository;
            _context = context;
        }

        public async Task<OperationResult<UserDto>> RegisterAsync(string username, string email, string password, string role = "Usuario")
        {
            try
            {
                var existingUser = await _userRepository.GetByEmailAsync(email);
                if (existingUser != null)
                    return OperationResult<UserDto>.Fail("El correo ya está registrado.");

                if (role != "Usuario" && role != "Admin")
                    return OperationResult<UserDto>.Fail("El rol especificado no es válido.");

                var user = new User
                {
                    Username = username.Trim(),
                    Email = email.Trim().ToLower(),
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                    Rol = role,
                    RegistrationDate = DateTime.UtcNow
                };

                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();

                var dto = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Rol,
                    RegistrationDate = user.RegistrationDate
                };

                return OperationResult<UserDto>.Ok(dto);
            }
            catch (DbUpdateException ex)
            {
                return OperationResult<UserDto>.Fail("Error de base de datos: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                return OperationResult<UserDto>.Fail("Error al registrar usuario: " + ex.Message);
            }
        }

        public async Task<(bool Success, string Message, UserDto? Data)> AuthenticateAsync(string email, string password)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(email);
                if (user == null)
                    return (false, "Usuario no encontrado.", null);

                bool validPassword = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
                if (!validPassword)
                    return (false, "Contraseña incorrecta.", null);

                var dto = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Rol,
                    RegistrationDate = user.RegistrationDate
                };

                return (true, "Inicio de sesión exitoso.", dto);
            }
            catch (Exception ex)
            {
                return (false, "Error al autenticar: " + ex.Message, null);
            }
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Role = u.Rol,
                RegistrationDate = u.RegistrationDate
            });
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Rol,
                RegistrationDate = user.RegistrationDate
            };
        }

        public async Task<(bool Success, string Message, UserDto? Data)> UpdateAsync(int id, UserDto dto)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                    return (false, "Usuario no encontrado.", null);

                user.Username = dto.Username;
                user.Email = dto.Email;
                user.Rol = dto.Role;

                await _userRepository.UpdateAsync(user);
                await _userRepository.SaveChangesAsync();

                var updated = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Rol,
                    RegistrationDate = user.RegistrationDate
                };

                return (true, "Usuario actualizado correctamente.", updated);
            }
            catch (DbUpdateException ex)
            {
                return (false, "Error de base de datos: " + (ex.InnerException?.Message ?? ex.Message), null);
            }
            catch (Exception ex)
            {
                return (false, "Error al actualizar usuario: " + ex.Message, null);
            }
        }

        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                    return (false, "Usuario no encontrado.");

                await _userRepository.DeleteAsync(user);
                await _userRepository.SaveChangesAsync();

                return (true, "Usuario eliminado correctamente.");
            }
            catch (DbUpdateException ex)
            {
                return (false, "Error de base de datos: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                return (false, "Error al eliminar usuario: " + ex.Message);
            }
        }
    }
}
