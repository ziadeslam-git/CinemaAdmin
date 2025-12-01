namespace CinemaAdmin.Services
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file, string folder);
        Task DeleteFileAsync(string relativePath);
    }

    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        public FileService(IWebHostEnvironment env) => _env = env;

        public async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0) return string.Empty;

            // FIX: Whitelist allowed extensions
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(ext))
            {
                throw new InvalidOperationException($"File type {ext} is not allowed.");
            }

            var uploads = Path.Combine(_env.WebRootPath, "uploads", folder);
            if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(uploads, fileName);

            using var fs = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(fs);

            // return relative path for storage in DB (e.g., uploads/movies/xxx.png)
            return Path.Combine("uploads", folder, fileName).Replace("\\", "/");
        }

        public Task DeleteFileAsync(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return Task.CompletedTask;

            var full = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
            if (File.Exists(full)) File.Delete(full);
            return Task.CompletedTask;
        }
    }

}
