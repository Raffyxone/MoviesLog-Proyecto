using Microsoft.EntityFrameworkCore;
using MoviesLog.Domain.Common;
using MoviesLog.Domain.Entities;
using MoviesLog.Infrastructure.Context;

namespace MoviesLog.Infrastructure.Repositories
{
    public class GenreRepository
    {
        private readonly MoviesLogContext _context;
        public GenreRepository(MoviesLogContext context) { _context = context; }
        public async Task<OperationResult<List<Genre>>> GetAllAsync()
        {
            try { var list = await _context.Genres.ToListAsync(); return OperationResult<List<Genre>>.Ok(list); }
            catch (Exception ex) { return OperationResult<List<Genre>>.Fail(ex.Message); }
        }
        public async Task<OperationResult<Genre>> GetByIdAsync(int id)
        {
            try { var g = await _context.Genres.FindAsync(id); if (g == null) return OperationResult<Genre>.Fail("Not found"); return OperationResult<Genre>.Ok(g); }
            catch (Exception ex) { return OperationResult<Genre>.Fail(ex.Message); }
        }
        public async Task<OperationResult<Genre>> AddAsync(Genre genre)
        {
            try { await _context.Genres.AddAsync(genre); await _context.SaveChangesAsync(); return OperationResult<Genre>.Ok(genre); }
            catch (DbUpdateException ex) { return OperationResult<Genre>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<Genre>.Fail(ex.Message); }
        }
        public async Task<OperationResult<bool>> DeleteAsync(int id)
        {
            try { var g = await _context.Genres.FindAsync(id); if (g == null) return OperationResult<bool>.Fail("Not found"); _context.Genres.Remove(g); await _context.SaveChangesAsync(); return OperationResult<bool>.Ok(true); }
            catch (DbUpdateException ex) { return OperationResult<bool>.Fail(ex.InnerException?.Message ?? ex.Message); }
            catch (Exception ex) { return OperationResult<bool>.Fail(ex.Message); }
        }
    }
}
