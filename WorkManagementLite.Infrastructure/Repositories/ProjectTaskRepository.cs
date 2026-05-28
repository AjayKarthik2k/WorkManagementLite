using WorkManagementLite.Application.ProjectTasks;
using WorkManagementLite.Domain.Entities;

namespace WorkManagementLite.Infrastructure.Repositories;

public class ProjectTaskRepository : IProjectTaskRepository
{
    private readonly DatabaseContext _context;
    private readonly ISessionContext _sessionContext;

    public ProjectTaskRepository(DatabaseContext context, ISessionContext sessionContext)
    {
        _context = context;
        _sessionContext = sessionContext;
    }

    public async Task<ProjectTask> CreateProjectTaskAsync(ProjectTask task)
    {
        await _context.ProjectTasks.AddAsync(task);
        await _context.SaveChangesAsync();
        return task;
    }
}