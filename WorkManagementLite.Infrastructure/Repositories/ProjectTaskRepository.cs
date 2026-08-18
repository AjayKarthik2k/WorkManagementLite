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

    public async Task<List<ProjectTask>> GetProjectTasksAsync(GetProjectTasksRequest projectTaskQueryRequest)
    {
        IQueryable<ProjectTask> projectTaskQuery = _context.ProjectTasks;

        if (projectTaskQueryRequest.ProjectId.HasValue)
        {
            projectTaskQuery = projectTaskQuery.Where(t => t.ProjectId == projectTaskQueryRequest.ProjectId.Value);
        }

        if (projectTaskQueryRequest.Status.HasValue)
        {
            projectTaskQuery = projectTaskQuery.Where(t => t.Status == projectTaskQueryRequest.Status.Value);
        }

        if (projectTaskQueryRequest.Type.HasValue)
        {
            projectTaskQuery = projectTaskQuery.Where(t => t.Type == projectTaskQueryRequest.Type.Value);
        }

        if (projectTaskQueryRequest.AssignedToUser.HasValue)
        {
            projectTaskQuery = projectTaskQuery.Where(t => t.AssignedToUser == projectTaskQueryRequest.AssignedToUser.Value);
        }

        if (!string.IsNullOrEmpty(projectTaskQueryRequest.Search))
        {
            projectTaskQuery = projectTaskQuery.Where(t => t.Name.Contains(projectTaskQueryRequest.Search));
        }

        if (projectTaskQueryRequest.SortBy == "Name")
        {
            projectTaskQuery = projectTaskQuery.OrderBy(t => t.Name);
        }
        else
        {
            projectTaskQuery = projectTaskQuery.OrderByDescending(t => t.CreatedDtm);
        }

        // // apply pagination
        // var projectTasks = await projectTaskQuery.Skip((projectTaskQueryRequest.Page - 1) * projectTaskQueryRequest.PageSize)
        //     .Take(projectTaskQueryRequest.PageSize)
        //     .ToListAsync();

        return projectTaskQuery.ToList();
    }
}