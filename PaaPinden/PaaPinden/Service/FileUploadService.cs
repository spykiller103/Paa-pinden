using PaaPinden.Models;

namespace PaaPinden.Service
{
    public class FileUploadService : IFileUploadService
    {
        private ICurrentUserService _currentUser;

        public FileUploadService(ICurrentUserService currentUser)
        {
            _currentUser = currentUser;
        }

        public async Task<string> SaveFileAsync(IFormFile file, PostCategory postCategory)
        {
            string fileName = Path.GetFileName(file.FileName);
            string? userId = await _currentUser.GetUserIdAsync();

            string folderPath = Path.Combine($"wwwroot/Posts/{postCategory}/{userId}");
            string filePath = Path.Combine(folderPath, fileName);


            Directory.CreateDirectory(folderPath);
            await using var stream = new FileStream(filePath, FileMode.Create);

            await file.CopyToAsync(stream);

            return $"/Posts/{postCategory}/{userId}/{Uri.EscapeDataString(fileName)}";
        }
    }
}
