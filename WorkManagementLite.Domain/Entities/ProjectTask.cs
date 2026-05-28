using WorkManagementLite.Domain.BaseEntities;
using WorkManagementLite.Domain.Constants;

namespace WorkManagementLite.Domain.Entities;

public class ProjectTask : BaseEntity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public ProjectTaskType Type { get; private set; } = ProjectTaskType.Work;
    public ProjectTaskStatus Status { get; private set; } = ProjectTaskStatus.New;
    public long AssignedToUser { get; private set; }
    public DateTime DeliveryDate { get; private set; }
    public long ProjectId { get; set; }

    public ProjectTask(string name, string description, ProjectTaskType type, ProjectTaskStatus status, long assignedToUser, long projectId, long tenantId, DateTime deliveryDate)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Task name cannot be null or empty.");
        }

        if (tenantId <= 0)
        {
            throw new ArgumentException("Task must be associated with a valid tenant.");
        }
        if (projectId <= 0)
        {
            throw new InvalidDataException("Task must be associated to a Project");
        }
        if (status != ProjectTaskStatus.New)
        {
            throw new InvalidDataException("Only New task can be created");
        }
        if (deliveryDate.Date < DateTime.Now.Date)
        {
            throw new InvalidDataException("Delivery dates cannot be in past dates");
        }

        Name = name;
        Description = description;
        Type = type;
        Status = status;
        AssignedToUser = assignedToUser;
        ProjectId = projectId;
        TenantId = tenantId;
        DeliveryDate = deliveryDate;
    }
}