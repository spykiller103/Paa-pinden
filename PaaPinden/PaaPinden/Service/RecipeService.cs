using PaaPinden.DTO;
using PaaPinden.Models;
using PaaPinden.Persistence;

namespace PaaPinden.Service
{
    public class RecipeService : IRecipeService
    {
        private readonly ICurrentUserService _currentUser;
        private readonly IFileUploadService _fileUpload;
        private readonly IRecipeRepo _recipeRepo;
        private readonly IProjectRepo _projectRepo;

        public RecipeService(ICurrentUserService currentUser, IFileUploadService fileUpload, IRecipeRepo recipeRepo, IProjectRepo projectRepo)
        {
            _currentUser = currentUser;
            _fileUpload = fileUpload;
            _recipeRepo = recipeRepo;
            _projectRepo = projectRepo;
        }

        public async Task CreateRecipeAsync(RecipeDTO dto)
        {
            string? userId = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");

            if (dto.ProjectId is null)
                throw new ArgumentException("Du skal vælge et projekt.");

            string mediaPath = await _fileUpload.SaveFileAsync(dto.MediaType!, PostCategory.Recipe);

            Recipe recipe = new Recipe
            {
                MediaPath = mediaPath,
                Description = dto.Description,
                TimeUsage = dto.TimeUsage,
                KnittingNeedleSize = dto.KnittingNeedleSize,
                PostDate = DateTime.Now,
                ApplicationUserId = userId,
            };
            await _recipeRepo.CreateRecipeAsync(recipe);
        }

        public async Task DeleteRecipeAsync(int recipeId)
        {
            string? userId = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");

            Recipe? recipe = await _recipeRepo.GetRecipeByIdAsync(recipeId);

            if (recipe == null) return;

            if (recipe.ApplicationUserId != userId)
            {
                throw new UnauthorizedAccessException("Du kan kun slette dine egne opslag.");
            }
            await _recipeRepo.DeleteRecipeAsync(recipeId);
        }

        public async Task<Recipe?> GetRecipeByIdAsync(int recipeId)
        {
            return await _recipeRepo.GetRecipeByIdAsync(recipeId);
        }

        public async Task ToggleLikeAsync(int recipeId)
        {
            string? userId = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");

            await _recipeRepo.ToggleLikeAsync(recipeId, userId);
        }

        public async Task AddCommentAsync(int recipeId, string text)
        {
            string? userId = await _currentUser.GetUserIdAsync() ?? throw new UnauthorizedAccessException("Du skal være logget ind.");

            Comment comment = new Comment
            {
                RecipeId = recipeId,
                Text = text,
                Date = DateTime.Now,
                ApplicationUserId = userId
            };

            await _recipeRepo.AddCommentAsync(comment);
        }
    }
}