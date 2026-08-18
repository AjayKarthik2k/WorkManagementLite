using WorkManagementLite.Application.ProjectTasks;
using WorkManagementLite.Application.ProjectTasks.DTO;
using WorkManagementLite.Application.Result;
using WorkManagementLite.Domain.Constants;
using WorkManagementLite.Domain.Entities;

namespace WorkManagementLite.Application.Handlers;

public class ProjectTaskHandler
{
    private readonly IProjectTaskRepository _projectTaskRepository;
    private readonly ISessionContext _sessionContext;

    public ProjectTaskHandler(IProjectTaskRepository projectTaskRepository, ISessionContext sessionContext)
    {
        _projectTaskRepository = projectTaskRepository;
        _sessionContext = sessionContext;
    }

    public async Task<Result<CreateProjectTaskResponse>> CreateProjectTask(ProjectTaskCreateRequest projectTaskCreateRequest)
    {
        if (projectTaskCreateRequest == null)
            throw new InvalidDataException("Main task request is empty or null");

        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("User is not authenticated");

        if ((projectTaskCreateRequest.Type == ProjectTaskType.Epic ||
            projectTaskCreateRequest.Type == ProjectTaskType.Feature ||
            projectTaskCreateRequest.Type == ProjectTaskType.ChangeRequest)
        && !_sessionContext.UserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException($"Only admin users are allowed to create {projectTaskCreateRequest.Type}");
        }

        var projectTask = new ProjectTask(
            projectTaskCreateRequest.Name,
            projectTaskCreateRequest.Description,
            projectTaskCreateRequest.Type,
            projectTaskCreateRequest.Status,
            projectTaskCreateRequest.AssignedToUser,
            projectTaskCreateRequest.ProjectId,
            _sessionContext.TenantId,
            projectTaskCreateRequest.DeliveryDate
        );
        // var task = await _projectTaskRepository.CreateProjectTaskAsync(projectTask);
        var task = projectTask; // Mocking the created task for demonstration purposes
        return Result<CreateProjectTaskResponse>.Success(new CreateProjectTaskResponse
        {
            Id = task.Id,
            Name = task.Name,
            Type = task.Type.ToString(),
            Status = task.Status.ToString(),
            AssignedToUser = task.AssignedToUser,
            DeliveryDate = task.DeliveryDate
        });
    }

    public async Task<Result<GetProjectTaskQueryResponse>> GetProjectTasks(GetProjectTasksRequest projectTasksRequest)
    {
        if (projectTasksRequest == null)
            throw new InvalidDataException("Project tasks request is empty or null");

        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("User is not authenticated");

        var tasks = await _projectTaskRepository.GetProjectTasksAsync(projectTasksRequest);

        GetProjectTaskQueryResponse response = new GetProjectTaskQueryResponse
        {
            Items = tasks,
            TotalCount = tasks.Count
        };

        return Result<GetProjectTaskQueryResponse>.Success(response);
    }
}