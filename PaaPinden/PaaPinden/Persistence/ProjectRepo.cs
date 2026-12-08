using Microsoft.EntityFrameworkCore;
using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public class ProjectRepo : IProjectRepo
    {
        private readonly DbContextOptions<PaaPindenContext> _options;

        public ProjectRepo(DbContextOptions<PaaPindenContext> options)
        {
            _options = options;
        }

        public async Task<List<Project>> GetAllProjectsAsync()
        {
            PaaPindenContext? context = new PaaPindenContext(_options);

            return await context.Projects.ToListAsync();
        }

        public async Task<List<Project>> GetProjectsByUserIdAsync(string userId)
        {
             PaaPindenContext? context = new PaaPindenContext(_options);

            return await context.Projects
                .Where(project => project.ApplicationUserId == userId)
                .ToListAsync();
        }

        public async Task<Project> GetProjectByIdAsync(int id)
        {
             PaaPindenContext? context = new PaaPindenContext(_options);

            return await context.Projects
                .FirstOrDefaultAsync(project => project.Id == id);
        }

        public async Task CreateProjectAsync(string name, string yarn, string needleSize, string userId, string[,] cells)
        {
            Project project = new()
            {
                Name = name,
                Description = $"{yarn}, pinde {needleSize}",
                GridColorsJson = SerializeGrid(cells),
                ApplicationUserId = userId
            };

            PaaPindenContext? context = new PaaPindenContext(_options);

            context.Projects.Add(project);
            await context.SaveChangesAsync();
        }

        public async Task UpdateProjectAsync(int id, string name, string yarn, string needleSize, string userId, string[,] cells)
        {
            PaaPindenContext? context = new PaaPindenContext(_options);
            Project? project = await context.Projects
                .FirstOrDefaultAsync(project => project.Id == id && project.ApplicationUserId == userId);

            if (project is null)
            {
                return;
            }

            project.Name = name;
            project.Description = $"{yarn}, pinde {needleSize}";
            project.GridColorsJson = SerializeGrid(cells);

            await context.SaveChangesAsync();
        }

        private static string SerializeGrid(string[,] cells)
        {
            int rows = cells.GetLength(0);
            int columns = cells.GetLength(1);
            string[][] grid = new string[rows][];

            for (int row = 0; row < rows; row++)
            {
                grid[row] = new string[columns];

                for (int column = 0; column < columns; column++)
                {
                    grid[row][column] = cells[row, column] ?? string.Empty;
                }
            }

            return System.Text.Json.JsonSerializer.Serialize(grid);
        }

        public async Task DeleteProjectAsync(int id, string userId)
        {
            PaaPindenContext? context = new PaaPindenContext(_options);
            Project? project = await context.Projects
                .FirstOrDefaultAsync(project => project.Id == id && project.ApplicationUserId == userId);

            if (project is not null)
            {
                context.Projects.Remove(project);
            }

            await context.SaveChangesAsync();
        }
    }
}
