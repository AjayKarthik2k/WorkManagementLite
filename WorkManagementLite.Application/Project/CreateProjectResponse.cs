using System;

namespace WorkManagementLite.Application.Projects;

public class CreateProjectResponse
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}
