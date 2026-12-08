using PaaPinden.Models;

namespace PaaPinden.Service
{
    public interface IFileUploadService
    {
        Task<string> SaveFileAsync(IFormFile file, PostCategory postCategory);
    }
}
