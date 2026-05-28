namespace WorkManagementLite.Domain.Constants
{
    public enum ProjectTaskStatus
    {
        New,
        Active,
        Resolved,
        InHold,
        Closed,
        ReOpen
    }
    public enum ProjectTaskType
    {
        Work,
        Feature,
        ChangeRequest,
        Epic,
        Bug
    }
}