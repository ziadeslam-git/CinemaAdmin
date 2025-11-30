using CinemaAdmin.Models;
using CinemaAdmin.ViewModels.CinemaAdmin.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaAdmin.Services
{
    public record DashboardVM(int MoviesCount, int CategoriesCount, int CinemasCount, int ActorsCount, IEnumerable<Movie> LatestMovies);

    public class DashboardService
    {
        private readonly ApplicationDbContext _ctx;
        public DashboardService(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<DashboardVM> GetDashboardAsync()
        {
            var moviesCount = await _ctx.Movies.CountAsync();
            var categoriesCount = await _ctx.Categories.CountAsync();
            var cinemasCount = await _ctx.Cinemas.CountAsync();
            var actorsCount = await _ctx.Actors.CountAsync();

            var latestMovies = await _ctx.Movies
                .OrderByDescending(m => m.MovieId)
                .Take(5)
                .Include(m => m.MovieImages)
                .ToListAsync();

            return new DashboardVM(moviesCount, categoriesCount, cinemasCount, actorsCount, latestMovies);
        }
    }

}
