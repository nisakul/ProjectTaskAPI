
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ProjectTaskAPI.Data;
using ProjectTaskAPI.DTOs;
using System.Security.Claims;

namespace ProjectTaskAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Where(u => u.Ok)
                .Select(u => new UserGetDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            int userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            var user = await _context.Users
                .Where(u => u.Id == userId && u.Ok)
                .Select(u => new UserGetDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe(
            UserUpdateDto dto)
        {
            int userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Id == userId && u.Ok);

            if (user == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Name) ||
                !System.Net.Mail.MailAddress.TryCreate(
                    dto.Email, out _))
                return BadRequest("Geçersiz bilgiler.");

            var email = dto.Email.Trim().ToLowerInvariant();

            var exists = await _context.Users
                .AnyAsync(u =>
                    u.Email == email && u.Id != userId);

            if (exists)
                return BadRequest("Bu e-posta kullanılıyor.");

            user.Name = dto.Name.Trim();
            user.Email = email;

            await _context.SaveChangesAsync();

            return Ok(new UserGetDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            int currentUserId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            if (id == currentUserId)
                return BadRequest(
                    "Kendi hesabınızı silemezsiniz.");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.Ok);

            if (user == null)
                return NotFound();

            user.Ok = false;

            await _context.SaveWithCacheVersionAsync();

            return NoContent();
        }
    }
}
