using CinemaAdmin.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Repositories.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _ctx;
        public GenericRepository(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(T entity) => await _ctx.Set<T>().AddAsync(entity);
        public void Delete(T entity) => _ctx.Set<T>().Remove(entity);
        public async Task<IEnumerable<T>> GetAllAsync() => await _ctx.Set<T>().AsNoTracking().ToListAsync();
        public async Task<T?> GetByIdAsync(object id) => await _ctx.Set<T>().FindAsync(id);
        public async Task<int> CountAsync() => await _ctx.Set<T>().CountAsync();
        public void Update(T entity) => _ctx.Set<T>().Update(entity);
        public async Task SaveChangesAsync() => await _ctx.SaveChangesAsync();
    }

}
