using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CinemaAdmin.DTOs
{
    public class MovieDto
    {
        public int MovieId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? Status { get; set; }
        public DateTime DateTime { get; set; }
        public string? MainImage { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; } // Added for View performance
        public int CinemaId { get; set; }
        public string? CinemaName { get; set; } // Added for View performance
        public IEnumerable<string>? SubImages { get; set; }
        public IEnumerable<int>? ActorIds { get; set; }
    }

    public class MovieCreateDto
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        public string? Status { get; set; }

        public DateTime DateTime { get; set; } = DateTime.UtcNow;

        public IFormFile? MainImageFile { get; set; }
        public List<IFormFile>? SubImageFiles { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int CinemaId { get; set; }

        public List<int>? ActorIds { get; set; }
    }

    public class MovieUpdateDto
    {
        public int MovieId { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        public string? Status { get; set; }

        public DateTime DateTime { get; set; } = DateTime.UtcNow;

        // show existing main image
        public string? ExistingMainImage { get; set; }

        public IFormFile? MainImageFile { get; set; }
        public List<IFormFile>? SubImageFiles { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int CinemaId { get; set; }

        public List<int>? ActorIds { get; set; }
    }
}
