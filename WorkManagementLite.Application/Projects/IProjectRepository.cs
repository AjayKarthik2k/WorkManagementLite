using System;
using System.Collections.Generic;
using WorkManagementLite.Domain.Entities;

namespace WorkManagementLite.Application.Projects;

public interface IProjectRepository
{
    Task<Project> GetProjectByIdAsync(long id);
    Task<IEnumerable<Project>> GetAllProjectsByTenantAsync(long tenantId);
    Task<Project> CreateProjectAsync(Project project);
    Task UpdateProjectAsync(Project project);
    Task DeleteProjectAsync(long id);
    Task<bool> IsProjectNameUniqueAsync(string name);
}
