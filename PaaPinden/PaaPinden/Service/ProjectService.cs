using PaaPinden.Models;
using PaaPinden.Persistence;

namespace PaaPinden.Service
{
    public class ProjectService
    {
        private readonly IProjectRepo _projectRepo;
       
        public ProjectService(IProjectRepo projectRepo)
        {
            _projectRepo = projectRepo;
        }
        public async Task<List<Project>> GetAllProjectsAsync()
        {
            return await _projectRepo.GetAllProjectsAsync();
        }
        public async Task<List<Project>> GetProjectsByUserIdAsync(string userId)
        {
            return await _projectRepo.GetProjectsByUserIdAsync(userId);
        }
        public async Task<Project> GetProjectByIdAsync(int id)
        {
            return await _projectRepo.GetProjectByIdAsync(id);
        }
        public async Task CreateProjectAsync(string name, string yarn, string needleSize, string userId, string[,] cells)
        {
            await _projectRepo.CreateProjectAsync(name, yarn, needleSize, userId, cells);
        }
        public async Task UpdateProjectAsync(int id, string name, string yarn, string needleSize, string userId, string[,] cells)
        {
            await _projectRepo.UpdateProjectAsync(id, name, yarn, needleSize, userId, cells);
        }
        public async Task DeleteProjectAsync(int id, string userId)
        {
            await _projectRepo.DeleteProjectAsync(id, userId);
        }

    }
}
