using CinemaAdmin.Models;
using CinemaAdmin.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Repositories.Implementations
{
    public class MovieRepository : GenericRepository<Movie>, IMovieRepository
    {
        private new readonly ApplicationDbContext _ctx;

        public MovieRepository(ApplicationDbContext ctx) : base(ctx)
        {
            _ctx = ctx;
        }

        public async Task<Movie?> GetWithDetailsAsync(int id)
        {
            return await _ctx.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .Include(m => m.MovieImages)
                .Include(m => m.MovieActors).ThenInclude(ma => ma.Actor)
                .FirstOrDefaultAsync(m => m.MovieId == id);
        }

        public async Task<IEnumerable<Movie>> GetPagedAsync(int page = 1, int pageSize = 20)
        {
            return await _ctx.Movies
                .Include(m => m.Category)
                .Include(m => m.Cinema)
                .OrderByDescending(m => m.MovieId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetLatestAsync(int count)
        {
            return await _ctx.Movies
                .OrderByDescending(m => m.MovieId)
                .Take(count)
                .Include(m => m.MovieImages)
                .AsNoTracking()
                .ToListAsync();
        }

       

        public void RemoveMovieImages(IEnumerable<MovieImage> images)
        {
            _ctx.MovieImages.RemoveRange(images);
        }

        public void RemoveMovieActors(IEnumerable<MovieActor> actors)
        {
            _ctx.MovieActors.RemoveRange(actors);
        }
    }
}
