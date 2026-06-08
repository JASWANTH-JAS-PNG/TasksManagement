using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models;
using System.Security.Claims;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Enforces authentication so User.FindFirst won't crash on null
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetTasks()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token.");
            }

            var userId = int.Parse(userIdClaim.Value);
            var tasks = _context.Tasks.Where(t => t.UserId == userId).ToList();

            return Ok(tasks);
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] TaskItem task)
        {
            // 1. Safely extract the User ID from the JWT Token
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token.");
            }

            var userId = int.Parse(userIdClaim.Value);

            // 2. Assign the background properties
            task.UserId = userId;
            task.Status = "Pending";

            // 3. Save to database
            _context.Tasks.Add(task);
            _context.SaveChanges();

            return Ok(task);
        }

        [HttpPatch("toggle/{id}")]
        public IActionResult Toggle(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task == null) return NotFound();

            task.Status = task.Status == "Pending" ? "Completed" : "Pending";

            _context.SaveChanges();

            return Ok(task);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task == null) return NotFound();

            _context.Tasks.Remove(task);
            _context.SaveChanges();

            return Ok("Deleted");
        }
    }
}