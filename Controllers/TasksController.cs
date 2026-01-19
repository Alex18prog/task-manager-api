using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Models;
using TaskManagerApi.Dtos;

namespace TaskManagerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static readonly List<TaskItem> _tasks = new();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_tasks);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateTaskDto dto)
        {
            var task = new TaskItem
            {
                Id = _tasks.Count + 1,
                Title = dto.Title,
                IsCompleted = dto.IsCompleted
            };

            _tasks.Add(task);

            return CreatedAtAction(
                nameof(GetById),
                new { id = task.Id },
                task
            );
        }
    }
}
