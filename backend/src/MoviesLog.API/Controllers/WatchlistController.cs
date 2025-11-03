using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoviesLog.Application.DTOs;
using MoviesLog.Application.Interfaces;

namespace MoviesLog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WatchlistController : ControllerBase
    {
        private readonly IWatchlistService _service;
        public WatchlistController(IWatchlistService service) { _service = service; }

        [HttpGet("{userld}")]
        public async Task<IActionResult> GetByUser(int userld)
        {
            var res = await _service.GetByUserAsync(userld);
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(res.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] WatchlistAddDto dto)
        {
            var res = await _service.AddAsync(dto.Userld, dto.Movield); // Usar dto
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(res.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _service.DeleteAsync(id);
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(new { message = "Deleted" });
        }
    }
}