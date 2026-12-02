using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public class ProjectRepo : IProjectRepo
    {
        private List<Project> listOfProjects;

        public async Task GetAllProjectsAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<Project> GetProjectByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task CreateProjectAsync(Project project)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteProjectAsync(Project project)
        {
            throw new NotImplementedException();
        }

        Task<List<Project>> IProjectRepo.GetAllProjectsAsync()
        {
            throw new NotImplementedException();
        }


    }
}
