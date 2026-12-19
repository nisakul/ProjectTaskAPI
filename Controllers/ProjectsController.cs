
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ProjectTaskAPI.Data;
using ProjectTaskAPI.Models;
using ProjectTaskAPI.DTOs;
using ProjectTaskAPI.Helpers;
using System.Security.Claims;
using System.Text.Json;

namespace ProjectTaskAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly RedisCacheHelper _cache;

        public ProjectsController(
            AppDbContext context,
            RedisCacheHelper cache)
        {
            _context = context;
            _cache = cache;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        private async Task<string> GetCacheKeyAsync()
        {
            var version = await _context.CacheVersions
                .Where(c => c.Id == 1)
                .Select(c => c.Version)
                .SingleAsync();

            return User.IsInRole("Admin")
                ? $"projects:admin:v{version}"
                : $"projects:user:{CurrentUserId}:v{version}";
        }

        private IQueryable<Project> AccessibleProjects()
        {
            int userId = CurrentUserId;
            bool isAdmin = User.IsInRole("Admin");

            return _context.Projects.Where(p =>
                p.Ok && p.User!.Ok &&
                (isAdmin || p.UserId == userId));
        }

        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            var cacheKey = await GetCacheKeyAsync();

            var cachedProjects =
                await _cache.GetAsync(cacheKey);

            if (cachedProjects != null)
            {
                var result = JsonSerializer
                    .Deserialize<List<ProjectGetDto>>(
                        cachedProjects);

                Response.Headers["X-Cache"] = "HIT";

                return Ok(result);
            }

            var projects = await AccessibleProjects()
                .Select(p => new ProjectGetDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt,
                    UserId = p.UserId
                })
                .ToListAsync();

            await _cache.SetAsync(
                cacheKey,
                JsonSerializer.Serialize(projects));

            Response.Headers["X-Cache"] = "MISS";

            return Ok(projects);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProject(int id)
        {
            var project = await AccessibleProjects()
                .Where(p => p.Id == id)
                .Select(p => new ProjectGetDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    CreatedAt = p.CreatedAt,
                    UserId = p.UserId
                })
                .FirstOrDefaultAsync();

            if (project == null)
                return NotFound();

            return Ok(project);
        }

        [HttpPost]
        public async Task<IActionResult> AddProject(
            ProjectInsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Proje adı boş olamaz.");

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Id == CurrentUserId && u.Ok);

            if (user == null)
                return Unauthorized();

            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                UserId = CurrentUserId,
                CreatedAt = DateTime.Now,
                Ok = true
            };

            _context.Projects.Add(project);

            await _context.SaveWithCacheVersionAsync();

            return Ok(new ProjectGetDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                CreatedAt = project.CreatedAt,
                UserId = project.UserId
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(
            int id, ProjectUpdateDto dto)
        {
            var project = await AccessibleProjects()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Proje adı boş olamaz.");

            project.Name = dto.Name;
            project.Description = dto.Description;

            await _context.SaveWithCacheVersionAsync();

            return Ok(new ProjectGetDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                CreatedAt = project.CreatedAt,
                UserId = project.UserId
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await AccessibleProjects()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
                return NotFound();

            project.Ok = false;

            await _context.SaveWithCacheVersionAsync();

            return NoContent();
        }
    }
}
