
using Domain.Enums;

namespace Application.DTOs.Role
{
    public class RoleCreateDto
    {
        public string Name { get; set; }
        public StatusEnum Status { get; set; }
        public List<int> PermissionIds { get; set; }
    }
}
