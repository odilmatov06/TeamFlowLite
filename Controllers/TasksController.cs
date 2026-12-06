
using Microsoft.AspNetCore.Mvc;
using TeamFlowLite.DTOs;
using TeamFlowLite.Services;

namespace TeamFlowLite.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTasks()
    {
        var tasks = await _taskService.GetAllAsync();

        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTaskById(int id)
    {
        var task = await _taskService.GetByIdAsync(id);

        if (task == null)
        {
            return NotFound("Task not found");
        }

        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask(CreateTaskDto dto)
    {
        var newTask = await _taskService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetTaskById),
            new { id = newTask.Id },
            newTask
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto dto)
    {
        var task = await _taskService.UpdateAsync(id, dto);

        if (task == null)
        {
            return NotFound("Task not found");
        }

        return Ok(task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var deleted = await _taskService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound("Task not found");
        }

        return NoContent();
    }
}
