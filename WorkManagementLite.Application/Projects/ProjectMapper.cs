using System;
using WorkManagementLite.Application.Projects.DTO;
using WorkManagementLite.Domain.Entities;

namespace WorkManagementLite.Application.Projects;

public static class ProjectMappings
{
    public static ProjectResponse ToResponse(this Project project) =>
        new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description
        };
}
