
using CinemaAdmin.Models;



namespace CinemaAdmin.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? Status { get; set; } // e.g., "Coming Soon", "Available"
        public DateTime DateTime { get; set; }
        public string? MainImage { get; set; }

        // FKs
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int CinemaId { get; set; }
        public Cinema? Cinema { get; set; }

        public ICollection<MovieImage> MovieImages { get; set; } = new List<MovieImage>();
        public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
    }


}
