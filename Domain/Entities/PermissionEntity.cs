using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Base;
using Domain.Enums;

namespace Domain.Entities
{
    public class PermissionEntity : BaseEntity
    {
        public string Name { get; set; }
        public StatusEnum Status { get; set; }
        public ICollection<RolePermissionEntity> RolePermissions { get; set; } = new List<RolePermissionEntity>();

    }
}
