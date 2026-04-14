using System;
using WorkManagementLite.Application.Projects;
using WorkManagementLite.Domain.Entities;

namespace WorkManagementLite.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly DatabaseContext _context;

    public ProjectRepository(DatabaseContext context)
    {
        _context = context;
    }

    public Task<Project> CreateProjectAsync(Project project)
    {
        throw new NotImplementedException();
    }

    public async Task<Project> GetProjecctByIdAsync(long id)
    {
        throw new NotImplementedException();

    }

    public Task<bool> IsProjectNameUniqueAsync(string name)
    {
        throw new NotImplementedException();
    }

    public Task<Project> UpdateProjectAsync(Project project)
    {
        throw new NotImplementedException();
    }
}
