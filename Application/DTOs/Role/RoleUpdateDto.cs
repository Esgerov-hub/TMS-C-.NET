using Domain.Enums;

namespace Application.DTOs.Role
{
    public class RoleUpdateDto
    {
        public StatusEnum Status { get; set; }
        public List<int> PermissionIds { get; set; }
    }
}
