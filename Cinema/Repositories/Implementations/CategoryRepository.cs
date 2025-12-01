using CinemaAdmin.Models;
using CinemaAdmin.Repositories.Interfaces;

namespace CinemaAdmin.Repositories.Implementations
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext ctx) : base(ctx) { }
    }
}
