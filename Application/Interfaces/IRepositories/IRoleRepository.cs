using Domain.Entities;


namespace Application.Interfaces.IRepositories
{
    public interface IRoleRepository
    {
        Task<List<RoleEntity>> GetAllAsync();
        Task<RoleEntity> GetByIdAsync(int id);
        Task AddAsync(RoleEntity role);
        Task EditAsync(RoleEntity role);
        Task DeleteAsync(int id);
    }
}
