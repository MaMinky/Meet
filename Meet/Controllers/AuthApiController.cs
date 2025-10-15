using Meet.Data; // Thay thế bằng namespace chứa DbContext thực tế
using Meet.DTOs; // Thư mục chứa DTOs
using Meet.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mime;
using Meet.Services;

namespace Meet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class AuthApiController : ControllerBase
    {
        private readonly MeetDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();
        public AuthApiController(MeetDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }
        // --- REGISTER ENDPOINT ---
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Kiểm tra email đã tồn tại
            var isEmailExist = await _context.Users.AnyAsync(u => u.Email == model.Email);
            if (isEmailExist)
            {
                return Conflict(new { message = "Email đã tồn tại." });
            }

            var user = new User
            {
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                DateCreated = DateTime.UtcNow,
                PasswordHash = _passwordHasher.HashPassword(null, model.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = _tokenService.CreateToken(user);

            return CreatedAtAction(nameof(Register), new AuthResponseDto
            {
                UserID = user.UserID,
                FullName = user.FullName ?? string.Empty,
                Email = user.Email,
                Token = token
            });
        }

        // --- LOGIN ENDPOINT ---
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null)
            {
                return Unauthorized(new { message = "Sai email hoặc mật khẩu." });
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);

            if (result == PasswordVerificationResult.Success)
            {
                var token = _tokenService.CreateToken(user);

                return Ok(new AuthResponseDto
                {
                    UserID = user.UserID,
                    FullName = user.FullName ?? string.Empty,
                    Email = user.Email,
                    Token = token
                });
            }

            return Unauthorized(new { message = "Sai email hoặc mật khẩu." });
        }

        // --- LOGOUT ENDPOINT ---

        [HttpPost("logout")]
        public IActionResult Logout()
        {

            return Ok(new { message = "Đăng xuất thành công (token cần được client loại bỏ)." });
        }
    }
}

