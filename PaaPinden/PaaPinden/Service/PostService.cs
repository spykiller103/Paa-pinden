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

            posts.AddRange(pinds.Select(p => new PostDTO
            {
                Id = p.Id,
                PostCategory = p.PostCategory,
                ApplicationUserId = p.ApplicationUserId,
                PostDate = p.PostDate,
                Description = p.Description,
                MediaPath = p.MediaPath,
                LikedBy = p.LikedBy.Select(u => u.Id).ToList(),
                Comments = p.Comments
            }));
            //posts.AddRange(projects.Select(p => p.Adapt<PostDTO>()));
            //posts.AddRange(recipes.Select(p => p.Adapt<PostDTO>()));

            return posts.OrderByDescending(p => p.PostDate).ToList();
        }

        public async Task<PostDTO> GetPostById(int id, PostCategory postCategory)
        {
            PostDTO? post;
            switch (postCategory)
            {
                case PostCategory.Pind:
                    Pind? pind = await _pindRepo.GetPindByIdAsync(id);
                    
                    post = new PostDTO
                    {
                        Id = pind.Id,
                        PostCategory = pind.PostCategory,
                        ApplicationUserId = pind.ApplicationUserId,
                        PostDate = pind.PostDate,
                        Description = pind.Description,
                        MediaPath = pind.MediaPath,
                        LikedBy = pind.LikedBy.Select(u => u.Id).ToList(),
                        Comments = pind.Comments
                    };
                    return post;

                case PostCategory.Recipe:
                    break;
            }
            return null;
        }
    }
}
