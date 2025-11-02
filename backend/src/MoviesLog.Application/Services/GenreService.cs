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
    public class GenreService : IGenreService
    {
        private readonly MoviesLogContext _context;

        public GenreService(MoviesLogContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<List<GenreDto>>> GetAllAsync()
        {
            try
            {
                var list = await _context.Genres
                    .Select(g => new GenreDto { Id = g.Id, GenreName = g.GenreName })
                    .ToListAsync();

                return OperationResult<List<GenreDto>>.Ok(list);
            }
            catch (Exception ex)
            {
                return OperationResult<List<GenreDto>>.Fail("Error al obtener géneros: " + ex.Message);
            }
        }

        public async Task<OperationResult<GenreDto>> CreateAsync(string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return OperationResult<GenreDto>.Fail("El nombre es obligatorio");

                if (await _context.Genres.AnyAsync(g => g.GenreName == name))
                    return OperationResult<GenreDto>.Fail("El género ya existe");

                var genre = new Genre { GenreName = name };
                _context.Genres.Add(genre);
                await _context.SaveChangesAsync();

                return OperationResult<GenreDto>.Ok(new GenreDto { Id = genre.Id, GenreName = genre.GenreName });
            }
            catch (DbUpdateException ex)
            {
                return OperationResult<GenreDto>.Fail("Error de base de datos: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                return OperationResult<GenreDto>.Fail("Error al crear género: " + ex.Message);
            }
        }

        public async Task<OperationResult<bool>> DeleteAsync(int id)
        {
            try
            {
                var genre = await _context.Genres.FindAsync(id);
                if (genre == null)
                    return OperationResult<bool>.Fail("Género no encontrado");

                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();

                return OperationResult<bool>.Ok(true);
            }
            catch (DbUpdateException ex)
            {
                return OperationResult<bool>.Fail("Error de base de datos: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                return OperationResult<bool>.Fail("Error al eliminar género: " + ex.Message);
            }
        }
    }
}
