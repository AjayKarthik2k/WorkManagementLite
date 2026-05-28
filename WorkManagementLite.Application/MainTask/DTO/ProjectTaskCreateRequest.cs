using WorkManagementLite.Domain.Constants;

namespace WorkManagementLite.Application.ProjectTasks.DTO;

public record ProjectTaskCreateRequest
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public ProjectTaskType Type { get; private set; } = ProjectTaskType.Work;
    public ProjectTaskStatus Status { get; private set; } = ProjectTaskStatus.New;
    public long AssignedToUser { get; private set; }
    public DateTime DeliveryDate { get; private set; }
    public long ProjectId { get; set; }
}