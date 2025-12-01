using CinemaAdmin.Models;
using CinemaAdmin.Repositories.Interfaces;

namespace CinemaAdmin.Repositories.Implementations
{
    public class CinemaRepository : GenericRepository<Cinema>, ICinemaRepository
    {
        public CinemaRepository(ApplicationDbContext ctx) : base(ctx) { }
    }
}
