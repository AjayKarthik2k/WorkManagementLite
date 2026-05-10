using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WorkManagementLite.Application.Projects;
using WorkManagementLite.Domain.Entities;

namespace WorkManagementLite.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly DatabaseContext _context;
    private readonly ISessionContext _sessionContext;

    public ProjectRepository(DatabaseContext context, ISessionContext sessionContext)
    {
        _context = context;
        _sessionContext = sessionContext;
    }

    public async Task<Project> CreateProjectAsync(Project project)
    {
        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<Project> GetProjectByIdAsync(long id)
    {
        return await _context.Projects
            .Where(x => x.TenantId == _sessionContext.TenantId && x.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Project>> GetAllProjectsByTenantAsync(long tenantId)
    {
        return await _context.Projects
            .Where(x => x.TenantId == tenantId)
            .ToListAsync();
    }

    public async Task<bool> IsProjectNameUniqueAsync(string name)
    {
        return !await _context.Projects
            .AnyAsync(x => x.TenantId == _sessionContext.TenantId && x.Name.Equals(name));
    }

    public async Task UpdateProjectAsync(Project project)
    {
        _context.Projects.Update(project);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteProjectAsync(long id)
    {
        var project = await GetProjectByIdAsync(id);
        if (project != null)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }
    }
}
