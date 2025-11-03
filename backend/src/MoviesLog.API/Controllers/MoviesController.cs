using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesLog.Application.DTOs;
using MoviesLog.Application.Interfaces;

namespace MoviesLog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _service;
        public MoviesController(IMovieService service) { _service = service; }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? title, [FromQuery] int? genreId)
        {
            var res = await _service.GetAllAsync(title, genreId);
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(res.Data);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var res = await _service.GetByIdAsync(id);
            if (!res.Success) return NotFound(new { message = res.Message });
            return Ok(res.Data);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MovieDto dto)
        {
            var res = await _service.CreateAsync(dto);
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(res.Data);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] MovieDto dto)
        {
            var res = await _service.UpdateAsync(dto);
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
