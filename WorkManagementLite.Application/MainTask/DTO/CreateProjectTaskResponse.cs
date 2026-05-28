namespace WorkManagementLite.Application.ProjectTasks.DTO;

public class CreateProjectTaskResponse
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public string Status { get; set; }
    public long AssignedToUser { get; set; }
    public DateTime DeliveryDate { get; set; }
    
}