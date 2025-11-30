using Application.DTOs.Role;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Application.Mappings;
using AutoMapper;
using Domain.Entities;
namespace Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repo;
        private readonly IMapper _mapper;
        public RoleService(IRoleRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<bool> AddAsync(RoleCreateDto dto)
        {
            var success = false;
            var role = _mapper.Map<RoleEntity>(dto);
            await _repo.AddAsync(role);
            if (role != null) success = true;
            return success;
        }

        public async Task<List<RoleDto>> GetAllAsync()
        {
            var roles = await _repo.GetAllAsync();
            return _mapper.Map<List<RoleDto>>(roles);
        }

        public async Task<RoleDto> GetByIdAsync(int id)
        {
            var role = await _repo.GetByIdAsync(id);
            return _mapper.Map<RoleDto>(role);
        }

        public async Task<bool> EditAsync(RoleUpdateDto dto)
        {
            var success = false;
            var role = _mapper.Map<RoleEntity>(dto);
            await _repo.EditAsync(role);
            if (role != null) success = true;
            return success;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id); 
            return true;
        }
    }
}
