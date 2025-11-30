using Microsoft.AspNetCore.Identity;

namespace CinemaAdmin.Models
{
    public class MovieImage
    {
        public int MovieImageId { get; set; }
        public string ImagePath { get; set; } = null!;
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
    }


}
