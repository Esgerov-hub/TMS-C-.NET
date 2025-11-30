using Domain.Base;
using Domain.Enums;

namespace Domain.Entities
{
    public class UserEntity : BaseEntity
    {
        public string Username { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public StatusEnum Status { get; set; }
        public ICollection<UserRoleEntity> UserRoles { get; set; } = new List<UserRoleEntity>();
        public ICollection<UserTaskEntity> UserTasks { get; set; } = new List<UserTaskEntity>();
    }
}
