using API_PRO.Context;
using API_PRO.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace API_PRO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly APIContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TasksController(APIContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var user = await _userManager.GetUserAsync(User);
            if (User.IsInRole("Admin"))
            {
                var taskadmin = await _context.Tasks.Include(t => t.User).Select(t => new {
                    t.Id,
                    t.Title,
                    UserName = t.User.UserName
                }).ToListAsync();

                return Ok(taskadmin);
        }
        var tasks = await _context.Tasks
            .Where(t => t.UserId == user.Id)
            .ToListAsync();

            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
                return NotFound();

            if (task.UserId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(Tasks task)
        {
            var user = await _userManager.GetUserAsync(User);
            task.UserId = user.Id;
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return Ok(task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, Tasks updatedTask)
        {
            var user = await _userManager.GetUserAsync(User);
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
                return NotFound();

            if (task.UserId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.IsCompleted = updatedTask.IsCompleted;

            await _context.SaveChangesAsync();
            return Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var task = await _context.Tasks.FindAsync(id);

            if (task == null)
                return NotFound();

            if (task.UserId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return Ok("Task deleted");
        }
    }
}
