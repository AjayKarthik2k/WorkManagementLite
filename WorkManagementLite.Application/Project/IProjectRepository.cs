using System;
using WorkManagementLite.Domain.Entities;

namespace WorkManagementLite.Application.Projects;

public interface IProjectRepository
{
    Task<Project> GetProjecctByIdAsync(long id);
    Task<Project> CreateProjectAsync(Project project);
    Task<Project> UpdateProjectAsync(Project project);
    Task<bool> IsProjectNameUniqueAsync(string name);

}
