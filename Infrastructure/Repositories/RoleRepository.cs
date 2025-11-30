using Domain.Entities;
using Application.Interfaces.IRepositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;

        public RoleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RoleEntity role)
        {
           await _context.AddAsync(role);
           await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
        }

        public async Task<List<RoleEntity>> GetAllAsync()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<RoleEntity> GetByIdAsync(int id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task EditAsync(RoleEntity role)
        {
            _context.Roles.Update(role);
            await _context.SaveChangesAsync();
        }
    }
}
