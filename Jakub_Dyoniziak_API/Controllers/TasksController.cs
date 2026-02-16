using Jakub_Dyoniziak_API.Domain;
using Jakub_Dyoniziak_API.Infrastructure;
using Jakub_Dyoniziak_API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;

namespace Jakub_Dyoniziak_API.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(TaskDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var project = await _context.Projects.FindAsync(dto.ProjectId);

            if (project == null)
                return NotFound();

            if (project.OwnerId != userId)
                return Forbid();

            var task = new TaskItem
            {
                Title = dto.Title,
                ProjectId = dto.ProjectId,
                AssignedUserId = dto.AssignedUserId
            };

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();

            return Ok(new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                ProjectId = task.ProjectId,
                AssignedUserId = task.AssignedUserId
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var task = await _context.TaskItems
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return NotFound();

            if (task.AssignedUserId != userId && task.Project.OwnerId != userId)
                return Forbid();

            task.Title = dto.Title;
            task.AssignedUserId = dto.AssignedUserId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var task = await _context.TaskItems
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return NotFound();

            if (task.Project.OwnerId != userId)
                return Forbid();

            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
