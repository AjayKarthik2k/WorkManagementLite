using WorkManagementLite.Domain.Entities;
namespace WorkManagementLite.Application.ProjectTasks;

public interface IProjectTaskRepository
{
    public Task<ProjectTask> CreateProjectTaskAsync(ProjectTask task);
    public Task<List<ProjectTask>> GetProjectTasksAsync(GetProjectTasksRequest projectTasksRequest);
}