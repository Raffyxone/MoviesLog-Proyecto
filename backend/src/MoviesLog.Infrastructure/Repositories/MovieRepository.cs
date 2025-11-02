using Microsoft.EntityFrameworkCore;
using MoviesLog.Domain.Common;
using MoviesLog.Domain.Entities;
using MoviesLog.Infrastructure.Context;

namespace MoviesLog.Infrastructure.Repositories
{
    public class MovieRepository
    {
        private readonly MoviesLogContext _context;
        public MovieRepository(MoviesLogContext context) { _context = context; }
        public async Task<OperationResult<List<Movie>>> GetAllAsync(string? title = null, int? genreId = null)
        {
            try
            {
                var query = _context.Movies.Include(m => m.Genre).AsQueryable();
                if (!string.IsNullOrWhiteSpace(title)) query = query.Where(m => m.Title.Contains(title));
                if (genreId.HasValue) query = query.Where(m => m.GenreId == genreId.Value);
                var list = await query.ToListAsync();
                return OperationResult<List<Movie>>.Ok(list);
            }
            catch (Exception ex) { return OperationResult<List<Movie>>.Fail(ex.Message); }
        }
        public async Task<OperationResult<Movie>> GetByIdAsync(int id)
        {
            try
            {
                var m = await _context.Movies.Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);
                if (m == null) return OperationResult<Movie>.Fail("Not found");
                return OperationResult<Movie>.Ok(m);
            }
            catch (Exception ex) { return OperationResult<Movie>.Fail(ex.Message); }
        }
        public async Task<OperationResult<Movie>> AddAsync(Movie movie)
        {
            try { await _context.Movies.AddAsync(movie); await _context.SaveChangesAsync(); return OperationResult<Movie>.Ok(movie); }
            catch (DbUpdateException ex) { return OperationResult<Movie>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<Movie>.Fail(ex.Message); }
        }
        public async Task<OperationResult<Movie>> UpdateAsync(Movie movie)
        {
            try { _context.Movies.Update(movie); await _context.SaveChangesAsync(); return OperationResult<Movie>.Ok(movie); }
            catch (DbUpdateException ex) { return OperationResult<Movie>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<Movie>.Fail(ex.Message); }
        }
        public async Task<OperationResult<bool>> DeleteAsync(int id)
        {
            try { var m = await _context.Movies.FindAsync(id); if (m == null) return OperationResult<bool>.Fail("Not found"); var inWatch = await _context.Watchlist.AnyAsync(w => w.MovieId == id); var inHist = await _context.History.AnyAsync(h => h.MovieId == id); if (inWatch || inHist) return OperationResult<bool>.Fail("Movie is in use"); _context.Movies.Remove(m); await _context.SaveChangesAsync(); return OperationResult<bool>.Ok(true); }
            catch (DbUpdateException ex) { return OperationResult<bool>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<bool>.Fail(ex.Message); }
        }
    }
}
