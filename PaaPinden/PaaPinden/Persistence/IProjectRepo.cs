using PaaPinden.Models;
namespace PaaPinden.Persistence
{
    public interface IProjectRepo
    {
        Task<List<Project>> GetAllProjectsAsync();
        Task<List<Project>> GetProjectsByUserIdAsync(string userId);
        Task<Project> GetProjectByIdAsync(int id);
        Task CreateProjectAsync(string name, string yarn, string needleSize, string userId, string[,] cells);
        Task UpdateProjectAsync(int id, string name, string yarn, string needleSize, string userId, string[,] cells);
        Task DeleteProjectAsync(int id, string userId);
    }
}
