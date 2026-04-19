using System;
using WorkManagementLite.Application.Projects;
using WorkManagementLite.Domain.Entities;

namespace WorkManagementLite.Application.Handlers;

public class ProjectHandler
{
    private readonly IProjectRepository _projectRepository;
    private readonly ISessionContext _sessionContext;
    public ProjectHandler(IProjectRepository projectRepository, ISessionContext sessionContext)
    {
        _projectRepository = projectRepository;
        _sessionContext = sessionContext;
    }

    public async Task<CreateProjectResponse> CreateProjectAsync(CreateProjectRequest projectRequest)
    {
        if (projectRequest == null)
        {
            throw new InvalidDataException("Project request is empty or null");
        }

        if (!_sessionContext.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("User is not authenticated");
        }
        if (!_sessionContext.UserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Only admin users are allowed to create Projects");
        }

        var IsProjectNameUnique = await _projectRepository.IsProjectNameUniqueAsync(projectRequest.Name);
        if (!IsProjectNameUnique)
        {
            throw new InvalidOperationException("Project name already exists");
        }

        var domainProject = new Project(projectRequest.Name, projectRequest.Description, _sessionContext.TenantId);
        var result = await _projectRepository.CreateProjectAsync(domainProject);
        if (result != null)
        {
            return new CreateProjectResponse()
            {
                Id = result.Id,
                Name = result.Name
            };
        }
        else
        {
            throw new InvalidOperationException("Project save failed");
        }
    }
}
