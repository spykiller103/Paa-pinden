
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
            IEnumerable<Recipe> recipes = await _recipeRepo.GetAllRecipesAsync();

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

            posts.AddRange(recipes.Select(r => new PostDTO
            {
                Id = r.Id,
                PostCategory = r.PostCategory,
                ApplicationUserId = r.ApplicationUserId,
                PostDate = r.PostDate,
                Description = r.Description,
                MediaPath = r.MediaPath,
                TimeUsage = r.TimeUsage,
                KnittingNeedleSize = r.KnittingNeedleSize,
                Material = r.Material,
                LikedBy = r.LikedBy.Select(u => u.Id).ToList(),
                Comments = r.Comments
            }));

            return posts.OrderByDescending(p => p.PostDate).ToList();
        }

        public async Task<PostDTO?> GetPostById(int id, PostCategory postCategory)
        {
            switch (postCategory)
            {
                case PostCategory.Pind:
                    Pind? pind = await _pindRepo.GetPindByIdAsync(id);

                    if (pind == null)
                        return null;

                    return new PostDTO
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

                case PostCategory.Recipe:
                    Recipe? recipe = await _recipeRepo.GetRecipeByIdAsync(id);

                    if (recipe == null)
                        return null;

                    return new PostDTO
                    {
                        Id = recipe.Id,
                        PostCategory = recipe.PostCategory,
                        ApplicationUserId = recipe.ApplicationUserId,
                        PostDate = recipe.PostDate,
                        Description = recipe.Description,
                        MediaPath = recipe.MediaPath,
                        TimeUsage = recipe.TimeUsage,
                        KnittingNeedleSize = recipe.KnittingNeedleSize,
                        Material = recipe.Material,
                        LikedBy = recipe.LikedBy.Select(u => u.Id).ToList(),
                        Comments = recipe.Comments
                    };
            }

            return null;
        }
    }
}
