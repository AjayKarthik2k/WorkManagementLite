using System;

namespace WorkManagementLite.Domain.BaseEntities
{
    public class BaseEntity
    {
        public long Id { get; set; }
        public long TenantId { get; set; }
        public DateTime CreatedDtm { get; set; }
        public long CretedBy { get; set; }
        public DateTime ModifiedDtm { get; set; }
        public long ModifiedBy { get; set; }

        protected BaseEntity()
        {
            CreatedDtm = DateTime.UtcNow;
            ModifiedDtm = DateTime.UtcNow;
        }
        protected void MarkAsUpdated()
        {
            ModifiedDtm = DateTime.UtcNow;
        }
    }
}
