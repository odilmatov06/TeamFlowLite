
using Microsoft.EntityFrameworkCore;
using TeamFlowLite.Data;
using TeamFlowLite.DTOs;
using TeamFlowLite.Models;
using Microsoft.Extensions.Logging;

namespace TeamFlowLite.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;
    private readonly ILogger<TaskService> _logger;
    public TaskService(AppDbContext context, ILogger<TaskService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        return await _context.Tasks.ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TaskItem> CreateAsync(CreateTaskDto dto)
    {
        _logger.LogInformation(
            "Creating a new task: {Title}", 
            dto.Title
        );

        var task = new TaskItem
        {
            Title = dto.Title,
            Status = dto.Status,
            ProjectId = dto.ProjectId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Task created successfully. ID: {TaskId}", 
            task.Id
        );

        return task;
    }

    public async Task<TaskItem?> UpdateAsync(int id, UpdateTaskDto dto)
    {
        var task = await GetByIdAsync(id);

        if (task == null)
        {
            return null;
        }

        task.Title = dto.Title;
        task.Status = dto.Status;
        task.ProjectId = dto.ProjectId;

        await _context.SaveChangesAsync();

        return task;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await GetByIdAsync(id);

        if (task == null)
        {
            return false;
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }
}