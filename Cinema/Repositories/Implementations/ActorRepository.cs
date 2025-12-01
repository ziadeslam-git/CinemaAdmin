using CinemaAdmin.Models;
using CinemaAdmin.Repositories.Interfaces;

namespace CinemaAdmin.Repositories.Implementations
{
    public class ActorRepository : GenericRepository<Actor>, IActorRepository
    {
        public ActorRepository(ApplicationDbContext ctx) : base(ctx) { }
    }
}
