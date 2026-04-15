using ETMS.Domain.Common;
using ETMS.Domain.Enums;

namespace ETMS.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }

        // Navigation Property
        public ICollection<TaskItem> Tasks { get; set; }
    }
}