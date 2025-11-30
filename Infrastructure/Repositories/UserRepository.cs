using Domain.Entities;
using Application.Interfaces.IRepositories;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UserEntity user)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<UserEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<UserEntity> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(UserEntity user)
        {
            throw new NotImplementedException();
        }
    }
}
