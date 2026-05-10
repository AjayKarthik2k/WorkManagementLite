using System;
using WorkManagementLite.Application.Projects;
using WorkManagementLite.Application.Projects.DTO;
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

    public async Task<ProjectResponse> GetProjectByIdAsync(long projectId)
    {
        var project = await _projectRepository.GetProjectByIdAsync(projectId);
        if (project == null)
            throw new InvalidOperationException($"Project with id {projectId} not found.");
        
        return project.ToResponse();
    }

    public async Task<IEnumerable<ProjectResponse>> GetAllProjectsAsync()
    {
        var projects = await _projectRepository.GetAllProjectsByTenantAsync(_sessionContext.TenantId);
        return projects.Select(p => p.ToResponse());
    }

    public async Task<ProjectResponse> CreateProjectAsync(CreateProjectRequest projectRequest)
    {
        if (projectRequest == null)
            throw new InvalidDataException("Project request is empty or null");

        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("User is not authenticated");

        if (!_sessionContext.UserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Only admin users are allowed to create projects");

        var isProjectNameUnique = await _projectRepository.IsProjectNameUniqueAsync(projectRequest.Name);
        if (!isProjectNameUnique)
            throw new InvalidOperationException("Project name already exists");

        var domainProject = new Project(projectRequest.Name, projectRequest.Description, _sessionContext.TenantId);
        var result = await _projectRepository.CreateProjectAsync(domainProject);
        
        return result.ToResponse();
    }

    public async Task<ProjectResponse> UpdateProjectAsync(long projectId, UpdateProjectRequest updateRequest)
    {
        if (updateRequest == null)
            throw new InvalidDataException("Update request is empty or null");

        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("User is not authenticated");

        if (!_sessionContext.UserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Only admin users are allowed to update projects");

        var project = await _projectRepository.GetProjectByIdAsync(projectId);
        if (project == null)
            throw new InvalidOperationException($"Project with id {projectId} not found");

        var isProjectNameUnique = await _projectRepository.IsProjectNameUniqueAsync(updateRequest.Name);
        if (!isProjectNameUnique && !project.Name.Equals(updateRequest.Name))
            throw new InvalidOperationException("Project name already exists");

        project.UpdateProject(updateRequest.Name, updateRequest.Description);
        await _projectRepository.UpdateProjectAsync(project);
        
        return project.ToResponse();
    }

    public async Task DeleteProjectAsync(long projectId)
    {
        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("User is not authenticated");

        if (!_sessionContext.UserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Only admin users are allowed to delete projects");

        var project = await _projectRepository.GetProjectByIdAsync(projectId);
        if (project == null)
            throw new InvalidOperationException($"Project with id {projectId} not found");

        await _projectRepository.DeleteProjectAsync(projectId);
    }

    public async Task<ProjectResponse> ArchiveProjectAsync(long projectId)
    {
        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("User is not authenticated");

        if (!_sessionContext.UserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Only admin users are allowed to archive projects");

        var project = await _projectRepository.GetProjectByIdAsync(projectId);
        if (project == null)
            throw new InvalidOperationException($"Project with id {projectId} not found");

        project.IsProjectArchived();
        await _projectRepository.UpdateProjectAsync(project);
        
        return project.ToResponse();
    }

    public async Task<ProjectResponse> UnarchiveProjectAsync(long projectId)
    {
        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("User is not authenticated");

        if (!_sessionContext.UserRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Only admin users are allowed to unarchive projects");

        var project = await _projectRepository.GetProjectByIdAsync(projectId);
        if (project == null)
            throw new InvalidOperationException($"Project with id {projectId} not found");

        project.IsProjectUnarchived();
        await _projectRepository.UpdateProjectAsync(project);
        
        return project.ToResponse();
    }
}
