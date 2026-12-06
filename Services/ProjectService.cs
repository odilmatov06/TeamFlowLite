
using Microsoft.EntityFrameworkCore;
using TeamFlowLite.Data;
using TeamFlowLite.DTOs;
using TeamFlowLite.Models;

namespace TeamFlowLite.Services;

public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;
    public ProjectService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Project>> GetAllAsync()
    {
        return await _context.Projects.ToListAsync();
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        return await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Project> CreateAsync(CreateProjectDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<Project?> UpdateAsync(int id, UpdateProjectDto dto)
    {
        var project = await GetByIdAsync(id);

        if (project == null)
        {
            return null;
        }

        project.Name = dto.Name;
        project.Description = dto.Description;

        await _context.SaveChangesAsync();

        return project;   
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await GetByIdAsync(id);

        if (project == null)
        {
            return false;
        }   

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        return true;
    }
}