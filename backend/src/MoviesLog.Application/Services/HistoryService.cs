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
    public class HistoryService : IHistoryService
    {
        private readonly MoviesLogContext _context;

        public HistoryService(MoviesLogContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<List<HistoryDto>>> GetByUserAsync(int userId)
        {
            try
            {
                var list = await _context.History
                    .Include(h => h.Movie)
                    .ThenInclude(m => m.Genre)
                    .Where(h => h.UserId == userId)
                    .Select(h => new HistoryDto
                    {
                        Id = h.Id,
                        UserId = h.UserId,
                        MovieId = h.MovieId,
                        DateWatched = h.DateWatched,
                        Rating = h.Rating,
                        MovieTitle = h.Movie.Title,
                        GenreName = h.Movie.Genre.GenreName,
                        PosterLink = h.Movie.PosterLink
                    })
                    .ToListAsync();

                return OperationResult<List<HistoryDto>>.Ok(list);
            }
            catch (Exception ex)
            {
                return OperationResult<List<HistoryDto>>.Fail("Error al obtener historial: " + ex.Message);
            }
        }

        public async Task<OperationResult<HistoryDto>> AddAsync(int userId, int movieId, int rating)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return OperationResult<HistoryDto>.Fail("Usuario no encontrado");

                var movie = await _context.Movies.FindAsync(movieId);
                if (movie == null)
                    return OperationResult<HistoryDto>.Fail("Película no encontrada");

                var exists = await _context.History.AnyAsync(h => h.UserId == userId && h.MovieId == movieId);
                if (exists)
                    return OperationResult<HistoryDto>.Fail("Esta película ya está en tu historial");

                var fromWatchlist = await _context.Watchlist.FirstOrDefaultAsync(w => w.UserId == userId && w.MovieId == movieId);
                if (fromWatchlist != null)
                {
                    _context.Watchlist.Remove(fromWatchlist);
                    await _context.SaveChangesAsync();
                }

                var record = new History
                {
                    UserId = userId,
                    MovieId = movieId,
                    Rating = rating,
                    DateWatched = DateTime.UtcNow
                };

                _context.History.Add(record);
                await _context.SaveChangesAsync();

                var dto = new HistoryDto
                {
                    Id = record.Id,
                    UserId = record.UserId,
                    MovieId = record.MovieId,
                    Rating = record.Rating,
                    DateWatched = record.DateWatched
                };

                return OperationResult<HistoryDto>.Ok(dto);
            }
            catch (DbUpdateException ex)
            {
                return OperationResult<HistoryDto>.Fail("Error de base de datos: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                return OperationResult<HistoryDto>.Fail("Error al añadir al historial: " + ex.Message);
            }
        }
    }
}
