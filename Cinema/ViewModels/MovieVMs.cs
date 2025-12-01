using CinemaAdmin.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaAdmin.ViewModels
{
    public class MovieCreateVM : MovieCreateDto
    {
        public SelectList? Categories { get; set; }
        public SelectList? Cinemas { get; set; }
        public MultiSelectList? Actors { get; set; }
    }

    public class MovieUpdateVM : MovieUpdateDto
    {
        public SelectList? Categories { get; set; }
        public SelectList? Cinemas { get; set; }
        public MultiSelectList? Actors { get; set; }
    }
}
