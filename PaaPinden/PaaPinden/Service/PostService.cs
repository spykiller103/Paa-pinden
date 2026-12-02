using Mapster;
using PaaPinden.DTO;
using PaaPinden.Models;
using PaaPinden.Persistence;

namespace PaaPinden.Service
{
    public class PostService : IPostService
    {
        private readonly IPindRepo _pindRepo;
        private readonly IProjectRepo _projectRepo;
        private readonly IRecipeRepo _recipeRepo;

        public PostService(IPindRepo pindRepo, IProjectRepo projectRepo, IRecipeRepo recipeRepo)
        {
            _pindRepo = pindRepo;
            _projectRepo = projectRepo;
            _recipeRepo = recipeRepo;
        }

        public async Task<List<PostDTO>> GetAllPosts()
        {
            List<PostDTO> posts = new List<PostDTO>();

            IEnumerable<Pind> pinds = await _pindRepo.GetAllPindsAsync();
            //IEnumerable<Project> projects = await _projectRepo.GetAllProjectsAsync();
            //IEnumerable<Recipe> recipes = await _recipeRepo.GetAllRecipesAsync();

            posts.AddRange(pinds.Select(p => p.Adapt<PostDTO>()));
            //posts.AddRange(projects.Select(p => p.Adapt<PostDTO>()));
            //posts.AddRange(recipes.Select(p => p.Adapt<PostDTO>()));

            return posts.OrderByDescending(p => p.PostDate).ToList();
        }
    }
}
