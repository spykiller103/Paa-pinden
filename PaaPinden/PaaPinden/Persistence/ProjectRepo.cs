using Microsoft.EntityFrameworkCore;
using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public class ProjectRepo : IProjectRepo
    {
        private readonly PaaPindenContext _context;
        public ProjectRepo(PaaPindenContext context)
        {
            _context = context;
        }
        public async Task<List<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects
                .Include(p => p.ApplicationUser)
                 .ToListAsync();
        }

        public async Task<Project> GetProjectByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task CreateProjectAsync(Project project)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteProjectAsync(int projectId)
        {
            throw new NotImplementedException();
        }
    }
}
