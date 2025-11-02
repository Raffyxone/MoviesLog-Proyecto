using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesLog.Application.DTOs;
using MoviesLog.Application.Interfaces;

namespace MoviesLog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IGenreService _service;
        public GenresController(IGenreService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var res = await _service.GetAllAsync();
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(res.Data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GenreAddDto dto)
        {
            var res = await _service.CreateAsync(dto.GenreName); // Usar dto.GenreName
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(res.Data);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _service.DeleteAsync(id);
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(new { message = "Deleted" });
        }
    }
}