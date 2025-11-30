namespace CinemaAdmin.DTOs
{
   
    
        public record CategoryDto(int CategoryId, string Name);
        public record CategoryCreateDto(string Name);
        public record CategoryUpdateDto(int CategoryId, string Name);

    
}
