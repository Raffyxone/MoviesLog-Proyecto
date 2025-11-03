using Microsoft.EntityFrameworkCore;
using MoviesLog.Domain.Common;
using MoviesLog.Domain.Entities;
using MoviesLog.Infrastructure.Context;

namespace MoviesLog.Infrastructure.Repositories
{
    public class WatchlistRepository
    {
        private readonly MoviesLogContext _context;
        public WatchlistRepository(MoviesLogContext context) { _context = context; }
        public async Task<OperationResult<List<Watchlist>>> GetByUserAsync(int userId)
        {
            try { var list = await _context.Watchlist.Include(w => w.Movie).ThenInclude(m => m.Genre).Where(w => w.UserId == userId).ToListAsync(); return OperationResult<List<Watchlist>>.Ok(list); }
            catch (Exception ex) { return OperationResult<List<Watchlist>>.Fail(ex.Message); }
        }
        public async Task<OperationResult<Watchlist>> AddAsync(int userId, int movieId)
        {
            try
            {
                if (await _context.Watchlist.AnyAsync(w => w.UserId == userId && w.MovieId == movieId)) return OperationResult<Watchlist>.Fail("Already exists");
                var item = new Watchlist { UserId = userId, MovieId = movieId, DateWatched = DateTime.UtcNow };
                await _context.Watchlist.AddAsync(item);
                await _context.SaveChangesAsync();
                return OperationResult<Watchlist>.Ok(item);
            }
            catch (DbUpdateException ex) { return OperationResult<Watchlist>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<Watchlist>.Fail(ex.Message); }
        }
        public async Task<OperationResult<bool>> DeleteAsync(int id)
        {
            try { var r = await _context.Watchlist.FindAsync(id); if (r == null) return OperationResult<bool>.Fail("Not found"); _context.Watchlist.Remove(r); await _context.SaveChangesAsync(); return OperationResult<bool>.Ok(true); }
            catch (DbUpdateException ex) { return OperationResult<bool>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<bool>.Fail(ex.Message); }
        }
    }
}
