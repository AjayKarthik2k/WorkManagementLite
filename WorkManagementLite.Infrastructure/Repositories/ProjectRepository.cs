using System;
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

    public async Task<Project> GetProjecctByIdAsync(long id)
    {
        throw new NotImplementedException();

    }

    public async Task<bool> IsProjectNameUniqueAsync(string name)
    {
        return !await _context.Projects.AnyAsync(x => x.TenantId == _sessionContext.TenantId && x.Name.Equals(name));
    }

    public Task<Project> UpdateProjectAsync(Project project)
    {
        throw new NotImplementedException();
    }
}
