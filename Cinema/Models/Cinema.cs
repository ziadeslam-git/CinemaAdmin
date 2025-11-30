namespace CinemaAdmin.Models
{
    public class Cinema
    {
        public int CinemaId { get; set; }
        public string Name { get; set; } = null!;
        public string? Image { get; set; }
        public string? Description { get; set; }
        public string Location { get; set; } = "";
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }


}
