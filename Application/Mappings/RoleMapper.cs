using AutoMapper;
using Application.DTOs.Role;
using Domain.Entities;

namespace Application.Mappings
{
    public class RoleMapper : Profile
    {
        public RoleMapper() 
        {
            CreateMap<RoleEntity, RoleDto>();
            CreateMap<RoleCreateDto, RoleEntity>();
            CreateMap<RoleUpdateDto, RoleEntity>();
        }
    }
}
