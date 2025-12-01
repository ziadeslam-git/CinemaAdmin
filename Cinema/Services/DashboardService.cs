using CinemaAdmin.Models;
using CinemaAdmin.ViewModels.CinemaAdmin.ViewModels;
using Microsoft.EntityFrameworkCore;
using CinemaAdmin.Repositories.Interfaces;

namespace CinemaAdmin.Services
{
    public record DashboardVM(int MoviesCount, int CategoriesCount, int CinemasCount, int ActorsCount, IEnumerable<Movie> LatestMovies);

    public class DashboardService
    {
        private readonly IMovieRepository _movieRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ICinemaRepository _cinemaRepo;
        private readonly IActorRepository _actorRepo;

        public DashboardService(
            IMovieRepository movieRepo,
            ICategoryRepository categoryRepo,
            ICinemaRepository cinemaRepo,
            IActorRepository actorRepo)
        {
            _movieRepo = movieRepo;
            _categoryRepo = categoryRepo;
            _cinemaRepo = cinemaRepo;
            _actorRepo = actorRepo;
        }

        public async Task<DashboardVM> GetDashboardAsync()
        {
            var moviesTask = _movieRepo.CountAsync();
            var categoriesTask = _categoryRepo.CountAsync();
            var cinemasTask = _cinemaRepo.CountAsync();
            var actorsTask = _actorRepo.CountAsync();
            var latestMoviesTask = _movieRepo.GetLatestAsync(5);

            await Task.WhenAll(moviesTask, categoriesTask, cinemasTask, actorsTask, latestMoviesTask);

            return new DashboardVM(
                await moviesTask,
                await categoriesTask,
                await cinemasTask,
                await actorsTask,
                await latestMoviesTask
            );
        }
    }

}
