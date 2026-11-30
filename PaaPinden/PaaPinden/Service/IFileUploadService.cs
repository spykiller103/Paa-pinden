namespace PaaPinden.Service
{
    public interface IFileUploadService
    {
        Task<string> SaveFileAsync(IFormFile file);

    }
}
