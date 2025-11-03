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
    public class HistoryController : ControllerBase
    {
        private readonly IHistoryService _service;
        public HistoryController(IHistoryService service) { _service = service; }

        [HttpGet("{userld}")]
        public async Task<IActionResult> GetByUser(int userld)
        {
            var res = await _service.GetByUserAsync(userld);
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(res.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] HistoryAddDto dto)
        {
            var res = await _service.AddAsync(dto.Userld, dto.Movield, dto.Rating); // Usar dto
            if (!res.Success) return BadRequest(new { message = res.Message });
            return Ok(res.Data);
        }
    }
}