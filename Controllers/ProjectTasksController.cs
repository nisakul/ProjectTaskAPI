using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ProjectTaskAPI.Data;
using ProjectTaskAPI.Models;
using ProjectTaskAPI.DTOs;
using System.Security.Claims;

namespace ProjectTaskAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectTasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjectTasksController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        private IQueryable<ProjectTask> AccessibleTasks()
        {
            int userId = CurrentUserId;
            bool isAdmin = User.IsInRole("Admin");

            return _context.ProjectTasks.Where(t =>
                t.Ok &&
                t.Project!.Ok &&
                t.Project.User!.Ok &&
                (isAdmin || t.Project.UserId == userId));
        }

        private TaskGetDto ToDto(ProjectTask task)
        {
            return new TaskGetDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                CreatedAt = task.CreatedAt,
                DueDate = task.DueDate,
                ProjectId = task.ProjectId
            };
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var tasks = await AccessibleTasks().ToListAsync();

            return Ok(tasks.Select(ToDto).ToList());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var task = await AccessibleTasks()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return NotFound();

            return Ok(ToDto(task));
        }

        [HttpPost]
        public async Task<IActionResult> AddTask(
            TaskInsertDto dto)
        {
            int userId = CurrentUserId;
            bool isAdmin = User.IsInRole("Admin");

            var project = await _context.Projects
                .FirstOrDefaultAsync(p =>
                    p.Id == dto.ProjectId &&
                    p.Ok && p.User!.Ok &&
                    (isAdmin || p.UserId == userId));

            if (project == null)
                return NotFound("Proje bulunamadı.");

            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Görev adı boş olamaz.");

            var task = new ProjectTask
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                ProjectId = dto.ProjectId,
                Status = "ToDo",
                CreatedAt = DateTime.Now,
                Ok = true
            };

            _context.ProjectTasks.Add(task);
            await _context.SaveChangesAsync();

            return Ok(ToDto(task));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(
            int id, TaskUpdateDto dto)
        {
            var task = await AccessibleTasks()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Görev adı boş olamaz.");

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.DueDate = dto.DueDate;

            await _context.SaveChangesAsync();

            return Ok(ToDto(task));
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id, [FromQuery] string status)
        {
            if (status != "ToDo" &&
                status != "InProgress" &&
                status != "Done")
            {
                return BadRequest("Geçersiz görev durumu.");
            }

            var task = await AccessibleTasks()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return NotFound();

            task.Status = status;

            await _context.SaveChangesAsync();

            return Ok(ToDto(task));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await AccessibleTasks()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return NotFound();

            task.Ok = false;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}