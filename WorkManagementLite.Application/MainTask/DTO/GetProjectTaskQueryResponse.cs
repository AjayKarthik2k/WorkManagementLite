using WorkManagementLite.Domain.Entities;

public class GetProjectTaskQueryResponse
{
    public List<ProjectTask> Items { get; set; }
    public long TotalCount { get; set; }
}