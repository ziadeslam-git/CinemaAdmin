using CinemaAdmin.Models;

namespace CinemaAdmin.Repositories.Interfaces
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        Task<Movie?> GetWithDetailsAsync(int id);
        Task<IEnumerable<Movie>> GetPagedAsync(int page = 1, int pageSize = 20);
        Task<IEnumerable<Movie>> GetLatestAsync(int count);
        void RemoveMovieImages(IEnumerable<MovieImage> images);
        void RemoveMovieActors(IEnumerable<MovieActor> actors);
    }
}
