using ETMS.Domain.Common;
using ETMS.Domain.Enums;
using TaskStatusEnum = ETMS.Domain.Enums.TaskStatus;

namespace ETMS.Domain.Entities
{
    public class TaskItem : BaseEntity
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public TaskStatusEnum Status { get; set; }

        public TaskPriority Priority { get; set; }

        public DateTime DueDate { get; set; }

        // Foreign Keys
        public Guid ProjectId { get; set; }
        public Guid AssignedToUserId { get; set; }

        // Navigation
        public Project Project { get; set; }
        public User AssignedToUser { get; set; }
    }
}