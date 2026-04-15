using ETMS.Domain.Common;
using ETMS.Domain.Enums;

namespace ETMS.Domain.Entities
{
    public class Project : BaseEntity
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public ProjectStatus Status { get; set; }

        public Guid ManagerId { get; set; }

        // Navigation
        public User Manager { get; set; }

        public ICollection<TaskItem> Tasks { get; set; }
    }
}