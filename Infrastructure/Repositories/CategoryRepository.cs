using Domain.Entities;
using Application.Interfaces.IRepositories;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context) 
        { 
            _context = context;
        }

        public async Task AddAsync(CategoryEntity category)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<CategoryEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<CategoryEntity> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(CategoryEntity category)
        {
            throw new NotImplementedException();
        }
    }
}
