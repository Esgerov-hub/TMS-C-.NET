using Domain.Entities;
using Application.Interfaces.IRepositories;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(TaskEntity task)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<TaskEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<TaskEntity> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(TaskEntity task)
        {
            throw new NotImplementedException();
        }
    }
}
