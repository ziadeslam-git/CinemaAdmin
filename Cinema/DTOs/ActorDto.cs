namespace CinemaAdmin.DTOs
{
    public class ActorDto
    {
        public int ActorId { get; set; }
        public string Name { get; set; } = null!;
        public string? Image { get; set; }
    }

    public class ActorCreateDto
    {
        public string Name { get; set; } = null!;
        public IFormFile? ImageFile { get; set; }
    }

    public class ActorUpdateDto
    {
        public int ActorId { get; set; }
        public string Name { get; set; } = null!;
        public IFormFile? ImageFile { get; set; }

        // مهم جدًا للـ Edit
        public string? ExistingImage { get; set; }
    }
}
