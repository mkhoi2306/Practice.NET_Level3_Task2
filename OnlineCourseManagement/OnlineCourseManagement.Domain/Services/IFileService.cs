using Microsoft.AspNetCore.Http;

namespace OnlineCourseManagement.Domain.Services
{
    public interface IFileService
    {
        Task<string> UploadFileAsync(IFormFile file, string folder);
        Task<bool> DeleteFileAsync(string filePath);
        Task<byte[]> GetFileAsync(string filePath);
        bool IsValidImageFile(IFormFile file);
        bool IsValidVideoFile(IFormFile file);
        bool IsValidDocumentFile(IFormFile file);
    }
}
