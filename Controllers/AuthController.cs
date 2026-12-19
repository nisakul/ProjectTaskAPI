
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ProjectTaskAPI.Data;
using ProjectTaskAPI.Models;
using ProjectTaskAPI.DTOs;
using ProjectTaskAPI.Helpers;
using System.Net.Mail;

namespace ProjectTaskAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtTokenHelper _jwtTokenHelper;

        public AuthController(
            AppDbContext context,
            JwtTokenHelper jwtTokenHelper)
        {
            _context = context;
            _jwtTokenHelper = jwtTokenHelper;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            UserRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                !MailAddress.TryCreate(dto.Email, out _) ||
                string.IsNullOrWhiteSpace(dto.Password) ||
                dto.Password.Length < 5)
            {
                return BadRequest(
                    "Bilgileri kontrol ediniz. Şifre en az 5 karakter olmalıdır.");
            }

            var email = dto.Email.Trim().ToLowerInvariant();

            if (email.Length > 450)
                return BadRequest("E-posta adresi çok uzun.");

            var exists = await _context.Users
                .AnyAsync(u => u.Email == email);

            if (exists)
                return BadRequest("Bu e-posta zaten kayıtlı.");

            PasswordHelper.CreatePasswordHash(
                dto.Password,
                out string passwordHash,
                out string passwordSalt);

            var user = new User
            {
                Name = dto.Name.Trim(),
                Email = email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Role = "User",
                Ok = true
            };

            _context.Users.Add(user);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      (sqlEx.Number == 2601 ||
                       sqlEx.Number == 2627))
            {
                return BadRequest(
                    "Bu e-posta zaten kayıtlı.");
            }

            return Ok(new UserGetDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            UserLoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(
                    "E-posta ve şifre boş olamaz.");
            }

            var email = dto.Email.Trim().ToLowerInvariant();

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Email == email && u.Ok);

            if (user == null ||
                !PasswordHelper.VerifyPassword(
                    dto.Password,
                    user.PasswordHash,
                    user.PasswordSalt))
            {
                return Unauthorized(
                    "E-posta veya şifre hatalı.");
            }

            var token = _jwtTokenHelper.GenerateToken(user);

            return Ok(new
            {
                Token = token,
                Name = user.Name,
                Role = user.Role
            });
        }
    }
}
