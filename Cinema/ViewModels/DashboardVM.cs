using CinemaAdmin.Models;

namespace CinemaAdmin.ViewModels
{
    namespace CinemaAdmin.ViewModels
    {
        public class DashboardVM
        {
            public int MoviesCount { get; set; }
            public int CategoriesCount { get; set; }
            public int CinemasCount { get; set; }
            public int ActorsCount { get; set; }

            // قائمة آخر 5 أفلام
            public List<Movie> LatestMovies { get; set; } = new();
        }
    }

}
