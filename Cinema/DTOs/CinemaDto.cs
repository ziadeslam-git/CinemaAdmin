namespace CinemaAdmin.DTOs
{
    public record CinemaDto(int CinemaId, string Name, string? Image, string Location);

    public record CinemaCreateDto(string Name, IFormFile? ImageFile);

    public record CinemaUpdateDto(
        int CinemaId,
        string Name,
        string? ExistingImage,   // ← الصورة القديمة للعرض
        IFormFile? ImageFile     // ← صورة جديدة للرفع
    );
}
