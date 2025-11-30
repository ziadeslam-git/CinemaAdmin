using CinemaAdmin.Models;


namespace CinemaAdmin.Models
{
    public class Actor
    {
        public int ActorId { get; set; }
        public string Name { get; set; } = null!;
        public string? Image { get; set; }
        public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
    }

}
