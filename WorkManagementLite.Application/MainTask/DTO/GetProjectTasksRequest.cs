using WorkManagementLite.Domain.Constants;

public class GetProjectTasksRequest
{
    public long? ProjectId { get; set; }

    public ProjectTaskStatus? Status { get; set; }

    public ProjectTaskType? Type { get; set; }

    public long? AssignedToUser { get; set; }

    public string? Search { get; set; }

    public string SortBy { get; set; } = "CreatedDtm";

    public string SortOrder { get; set; } = "desc";

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

}