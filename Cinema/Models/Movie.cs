
using CinemaAdmin.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace CinemaAdmin.Models
{
    public class Movie
    {
        public int MovieId { get; set; }

        [Required(ErrorMessage = "Movie Name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = null!;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Range(0, 1000)]
        [Column(TypeName = "decimal(18, 2)")]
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
