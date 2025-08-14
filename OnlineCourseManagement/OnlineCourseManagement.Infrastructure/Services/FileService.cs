using Microsoft.AspNetCore.Http;
using OnlineCourseManagement.Domain.Services;

namespace OnlineCourseManagement.Infrastructure.Services
{
    public class FileService : IFileService
    {
        private readonly string _uploadsPath;
        private readonly string[] _allowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
        private readonly string[] _allowedVideoExtensions = { ".mp4", ".avi", ".mov", ".wmv", ".mkv", ".flv" };
        private readonly string[] _allowedDocumentExtensions = { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".txt", ".rtf" };
        private const long MaxFileSize = 100 * 1024 * 1024; // 100MB

        public FileService()
        {
            _uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(_uploadsPath);

            // Create subdirectories
            Directory.CreateDirectory(Path.Combine(_uploadsPath, "course-thumbnails"));
            Directory.CreateDirectory(Path.Combine(_uploadsPath, "lesson-videos"));
            Directory.CreateDirectory(Path.Combine(_uploadsPath, "lesson-documents"));
            Directory.CreateDirectory(Path.Combine(_uploadsPath, "instructor-profiles"));
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            if (file.Length > MaxFileSize)
                throw new ArgumentException($"File size exceeds maximum allowed size of {MaxFileSize / (1024 * 1024)}MB");

            var folderPath = Path.Combine(_uploadsPath, folder);
            Directory.CreateDirectory(folderPath);

            // Create unique filename
            var fileExtension = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return relative path for storing in database
            return Path.Combine("uploads", folder, fileName).Replace("\\", "/");
        }

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                    return false;

                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath);
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<byte[]> GetFileAsync(string filePath)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath);
            if (File.Exists(fullPath))
            {
                return await File.ReadAllBytesAsync(fullPath);
            }
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        public bool IsValidImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0) return false;

            var extension = Path.GetExtension(file.FileName).ToLower();
            var isValidExtension = _allowedImageExtensions.Contains(extension);
            var isValidContentType = file.ContentType.StartsWith("image/");

            return isValidExtension && isValidContentType;
        }

        public bool IsValidVideoFile(IFormFile file)
        {
            if (file == null || file.Length == 0) return false;

            var extension = Path.GetExtension(file.FileName).ToLower();
            var isValidExtension = _allowedVideoExtensions.Contains(extension);
            var isValidContentType = file.ContentType.StartsWith("video/");

            return isValidExtension && isValidContentType;
        }

        public bool IsValidDocumentFile(IFormFile file)
        {
            if (file == null || file.Length == 0) return false;

            var extension = Path.GetExtension(file.FileName).ToLower();
            return _allowedDocumentExtensions.Contains(extension);
        }
    }
}
