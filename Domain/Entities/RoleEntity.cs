using Domain.Base;
using Domain.Enums;

namespace Domain.Entities
{
    public class RoleEntity : BaseEntity
    {
        public string Name { get; set; }
        public StatusEnum Status { get; set; }
        public ICollection<RolePermissionEntity> RolePermissions { get; set; } = new List<RolePermissionEntity>();
        public ICollection<UserRoleEntity> UserRoles { get; set; } = new List<UserRoleEntity>();

    }
}
