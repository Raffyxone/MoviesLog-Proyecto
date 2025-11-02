using Microsoft.EntityFrameworkCore;
using MoviesLog.Application.DTOs;
using MoviesLog.Application.Interfaces;
using MoviesLog.Domain.Common;
using MoviesLog.Domain.Entities;
using MoviesLog.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoviesLog.Application.Services
{
    public class MovieService : IMovieService
    {
        private readonly MoviesLogContext _context;
        public MovieService(MoviesLogContext context) { _context = context; }
        public async Task<OperationResult<List<MovieDto>>> GetAllAsync(string? title, int? genreId)
        {
            try
            {
                var q = _context.Movies.Include(m => m.Genre).AsQueryable();
                if (!string.IsNullOrWhiteSpace(title)) q = q.Where(m => m.Title.Contains(title));
                if (genreId.HasValue) q = q.Where(m => m.GenreId == genreId.Value);
                var list = await q.Select(m => new MovieDto { Id = m.Id, Title = m.Title, ReleaseYear = m.ReleaseYear, Director = m.Director, Synopsis = m.Synopsis, PosterLink = m.PosterLink, TrailerLink = m.TrailerLink, GenreId = m.GenreId, GenreName = m.Genre.GenreName }).ToListAsync();
                return OperationResult<List<MovieDto>>.Ok(list);
            }
            catch (Exception ex) { return OperationResult<List<MovieDto>>.Fail(ex.Message); }
        }
        public async Task<OperationResult<MovieDto>> GetByIdAsync(int id)
        {
            try
            {
                var m = await _context.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
                if (m == null) return OperationResult<MovieDto>.Fail("Not found");
                return OperationResult<MovieDto>.Ok(new MovieDto { Id = m.Id, Title = m.Title, ReleaseYear = m.ReleaseYear, Director = m.Director, Synopsis = m.Synopsis, PosterLink = m.PosterLink, TrailerLink = m.TrailerLink, GenreId = m.GenreId, GenreName = m.Genre.GenreName });
            }
            catch (Exception ex) { return OperationResult<MovieDto>.Fail(ex.Message); }
        }
        public async Task<OperationResult<MovieDto>> CreateAsync(MovieDto dto)
        {
            try
            {
                var m = new Movie { Title = dto.Title, ReleaseYear = dto.ReleaseYear, Director = dto.Director, Synopsis = dto.Synopsis, PosterLink = dto.PosterLink, TrailerLink = dto.TrailerLink, GenreId = dto.GenreId };
                _context.Movies.Add(m);
                await _context.SaveChangesAsync();
                dto.Id = m.Id;
                return OperationResult<MovieDto>.Ok(dto);
            }
            catch (DbUpdateException ex) { return OperationResult<MovieDto>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<MovieDto>.Fail(ex.Message); }
        }
        public async Task<OperationResult<MovieDto>> UpdateAsync(MovieDto dto)
        {
            try
            {
                var m = await _context.Movies.FindAsync(dto.Id);
                if (m == null) return OperationResult<MovieDto>.Fail("Not found");
                m.Title = dto.Title; m.ReleaseYear = dto.ReleaseYear; m.Director = dto.Director; m.Synopsis = dto.Synopsis; m.PosterLink = dto.PosterLink; m.TrailerLink = dto.TrailerLink; m.GenreId = dto.GenreId;
                _context.Movies.Update(m);
                await _context.SaveChangesAsync();
                return OperationResult<MovieDto>.Ok(dto);
            }
            catch (DbUpdateException ex) { return OperationResult<MovieDto>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<MovieDto>.Fail(ex.Message); }
        }
        public async Task<OperationResult<bool>> DeleteAsync(int id)
        {
            try
            {
                var m = await _context.Movies.FindAsync(id);
                if (m == null) return OperationResult<bool>.Fail("Not found");
                var inWatch = await _context.Watchlist.AnyAsync(w => w.MovieId == id);
                var inHist = await _context.History.AnyAsync(h => h.MovieId == id);
                if (inWatch || inHist) return OperationResult<bool>.Fail("Movie is in use");
                _context.Movies.Remove(m);
                await _context.SaveChangesAsync();
                return OperationResult<bool>.Ok(true);
            }
            catch (DbUpdateException ex) { return OperationResult<bool>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<bool>.Fail(ex.Message); }
        }
    }
}
