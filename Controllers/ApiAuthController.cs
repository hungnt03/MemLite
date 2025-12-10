using MemLite.Models;
using MemLite.Repositories;
using MemLite.Services;
using MemLite.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MemLite.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _users;
        private readonly PasswordService _passwordService;
        private readonly JwtService _jwt;

        public AuthController(IUserRepository users, PasswordService passwordService, JwtService jwt)
        {
            _users = users;
            _passwordService = passwordService;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (await _users.ExistsAsync(dto.UserName))
                return BadRequest("User đã tồn tại");

            _passwordService.CreatePassword(dto.Password, out var hash, out var salt);

            var user = new User
            {
                UserName = dto.UserName,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "User",
                IsActive = true
            };

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();

            return Ok(new { message = "Đăng ký thành công" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _users.GetByUsernameAsync(dto.UserName);
            if (user == null) return Unauthorized("Sai tài khoản hoặc mật khẩu");

            if (!_passwordService.VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
                return Unauthorized("Sai tài khoản hoặc mật khẩu");

            if (!user.IsActive)
                return Unauthorized("Tài khoản chưa active");

            var token = _jwt.GenerateToken(user);

            return Ok(new
            {
                token,
                user = new { user.UserId, user.UserName, user.Role }
            });
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                UserName = User.Identity.Name,
                Role = User.FindFirst(ClaimTypes.Role)?.Value
            });
        }
    }
}