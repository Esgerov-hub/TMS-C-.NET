using Application.DTOs.Role;

namespace Application.Interfaces.IServices
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllAsync();
        Task<RoleDto> GetByIdAsync(int id);
        Task<bool> AddAsync(RoleCreateDto dto);
        Task<bool> EditAsync(RoleUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
