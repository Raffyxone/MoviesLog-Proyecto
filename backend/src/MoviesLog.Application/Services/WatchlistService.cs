using Microsoft.EntityFrameworkCore;
using MoviesLog.Application.DTOs;
using MoviesLog.Application.Interfaces;
using MoviesLog.Domain.Common;
using MoviesLog.Domain.Entities;
using MoviesLog.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoviesLog.Application.Services
{
    public class WatchlistService : IWatchlistService
    {
        private readonly MoviesLogContext _context;

        public WatchlistService(MoviesLogContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<List<WatchlistDto>>> GetByUserAsync(int userId)
        {
            try
            {
                var list = await _context.Watchlist
                    .Include(w => w.Movie)
                    .ThenInclude(m => m.Genre)
                    .Where(w => w.UserId == userId)
                    .Select(w => new WatchlistDto
                    {
                        Id = w.Id,
                        UserId = w.UserId,
                        MovieId = w.MovieId,
                        DateWatched = w.DateWatched,
                        MovieTitle = w.Movie.Title,
                        GenreName = w.Movie.Genre.GenreName,
                        PosterLink = w.Movie.PosterLink
                    })
                    .ToListAsync();

                if (!list.Any())
                    return OperationResult<List<WatchlistDto>>.Ok(new List<WatchlistDto>());

                return OperationResult<List<WatchlistDto>>.Ok(list);
            }
            catch (Exception ex)
            {
                return OperationResult<List<WatchlistDto>>.Fail("Error al obtener la lista: " + ex.Message);
            }
        }

        public async Task<OperationResult<WatchlistDto>> AddAsync(int userId, int movieId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return OperationResult<WatchlistDto>.Fail("Usuario no encontrado");

                var movie = await _context.Movies.FindAsync(movieId);
                if (movie == null)
                    return OperationResult<WatchlistDto>.Fail("Película no encontrada");

                var inWatchlist = await _context.Watchlist.AnyAsync(w => w.UserId == userId && w.MovieId == movieId);
                var inHistory = await _context.History.AnyAsync(h => h.UserId == userId && h.MovieId == movieId);

                if (inWatchlist)
                    return OperationResult<WatchlistDto>.Fail("La película ya está en tu lista de pendientes");

                if (inHistory)
                    return OperationResult<WatchlistDto>.Fail("La película ya está en tu historial");

                var item = new Watchlist
                {
                    UserId = userId,
                    MovieId = movieId,
                    DateWatched = DateTime.UtcNow
                };

                _context.Watchlist.Add(item);
                await _context.SaveChangesAsync();

                var dto = new WatchlistDto
                {
                    Id = item.Id,
                    UserId = userId,
                    MovieId = movieId,
                    DateWatched = item.DateWatched
                };

                return OperationResult<WatchlistDto>.Ok(dto);
            }
            catch (DbUpdateException ex)
            {
                return OperationResult<WatchlistDto>.Fail("Error de base de datos: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                return OperationResult<WatchlistDto>.Fail("Error al añadir a la lista: " + ex.Message);
            }
        }

        public async Task<OperationResult<bool>> DeleteAsync(int id)
        {
            try
            {
                var record = await _context.Watchlist.FindAsync(id);
                if (record == null)
                    return OperationResult<bool>.Fail("Película no encontrada en tu lista");

                _context.Watchlist.Remove(record);
                await _context.SaveChangesAsync();

                return OperationResult<bool>.Ok(true);
            }
            catch (DbUpdateException ex)
            {
                return OperationResult<bool>.Fail("Error de base de datos: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                return OperationResult<bool>.Fail("Error al eliminar: " + ex.Message);
            }
        }
    }
}
