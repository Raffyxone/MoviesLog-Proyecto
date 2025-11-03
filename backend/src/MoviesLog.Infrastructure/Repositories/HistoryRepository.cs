using Microsoft.EntityFrameworkCore;
using MoviesLog.Domain.Common;
using MoviesLog.Domain.Entities;
using MoviesLog.Infrastructure.Context;

namespace MoviesLog.Infrastructure.Repositories
{
    public class HistoryRepository
    {
        private readonly MoviesLogContext _context;
        public HistoryRepository(MoviesLogContext context) { _context = context; }
        public async Task<OperationResult<List<History>>> GetByUserAsync(int userId)
        {
            try { var list = await _context.History.Include(h => h.Movie).ThenInclude(m => m.Genre).Where(h => h.UserId == userId).ToListAsync(); return OperationResult<List<History>>.Ok(list); }
            catch (Exception ex) { return OperationResult<List<History>>.Fail(ex.Message); }
        }
        public async Task<OperationResult<History>> AddAsync(int userId, int movieId, int rating)
        {
            try
            {
                if (await _context.History.AnyAsync(h => h.UserId == userId && h.MovieId == movieId)) return OperationResult<History>.Fail("Already exists");
                var item = new History { UserId = userId, MovieId = movieId, Rating = rating, DateWatched = DateTime.UtcNow };
                await _context.History.AddAsync(item);
                await _context.SaveChangesAsync();
                return OperationResult<History>.Ok(item);
            }
            catch (DbUpdateException ex) { return OperationResult<History>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<History>.Fail(ex.Message); }
        }
        public async Task<OperationResult<bool>> DeleteAsync(int id)
        {
            try { var r = await _context.History.FindAsync(id); if (r == null) return OperationResult<bool>.Fail("Not found"); _context.History.Remove(r); await _context.SaveChangesAsync(); return OperationResult<bool>.Ok(true); }
            catch (DbUpdateException ex) { return OperationResult<bool>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<bool>.Fail(ex.Message); }
        }
    }
}
