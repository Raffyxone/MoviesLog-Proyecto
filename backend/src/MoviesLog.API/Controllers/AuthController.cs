using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MoviesLog.Application.DTOs;
using MoviesLog.Application.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MoviesLog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _config;

        public AuthController(IUserService userService, IConfiguration config)
        {
            _userService = userService;
            _config = config;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var res = await _userService.RegisterAsync(dto.Username, dto.Email, dto.Password, "Usuario");
            if (!res.Success)
                return BadRequest(new { message = res.Message });

            return Ok(new { message = "Usuario registrado correctamente", data = res.Data });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var res = await _userService.AuthenticateAsync(dto.Email, dto.Password);
            if (!res.Success)
                return Unauthorized(new { message = res.Message });

            var token = GenerateToken(res.Data!);
            return Ok(new { token, user = res.Data });
        }

        private string GenerateToken(UserDto user)
        {
            var key = _config["Jwt:Key"]!;
            var issuer = _config["Jwt:Issuer"]!;
            var audience = _config["Jwt:Audience"]!;
            var expireHours = int.Parse(_config["Jwt:ExpireHours"] ?? "12");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var creds = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                expires: DateTime.UtcNow.AddHours(expireHours),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("create-admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAdmin([FromBody] RegisterDto dto)
        {
            var res = await _userService.RegisterAsync(dto.Username, dto.Email, dto.Password, "Admin");
            if (!res.Success)
                return BadRequest(new { message = res.Message });

            return Ok(new { message = "Administrador creado correctamente", data = res.Data });
        }
    }
}
