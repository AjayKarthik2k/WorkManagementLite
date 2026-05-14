using WorkManagementLite.Domain.BaseEntities;

namespace WorkManagementLite.Domain.Entities;

public class Project : BaseEntity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsArchived { get; private set; }
    public Project(string Name, string Description, long TenantId)
    {
        if (string.IsNullOrEmpty(Name))
        {
            throw new ArgumentException("Project name cannot be null or empty.");
        }

        if (TenantId <= 0)
        {
            throw new ArgumentException("Project must be associated with a valid tenant.");
        }

        this.Name = Name;
        this.Description = Description;
        this.TenantId = TenantId;
    }

    public void UpdateProject(string Name, string Description)
    {
        if (TenantId <= 0)
        {
            throw new ArgumentException("Project must be associated with a valid tenant.");
        }
        
        if (string.IsNullOrEmpty(Name))
        {
            throw new ArgumentException("Project name cannot be null or empty.");
        }

        if (IsArchived)
        {
            throw new InvalidOperationException("Cannot update an archived project.");
        }

        this.Name = Name;
        this.Description = Description;
        MarkAsUpdated();
    }

    public void IsProjectArchived()
    {
        if (IsArchived)
        {
            throw new InvalidOperationException("Project is already archived.");
        }
        IsArchived = true;
        MarkAsUpdated();
    }

    public void IsProjectUnarchived()
    {
        if (!IsArchived)
        {
            throw new InvalidOperationException("Project is not archived.");
        }
        IsArchived = false;
        MarkAsUpdated();
    }
}
