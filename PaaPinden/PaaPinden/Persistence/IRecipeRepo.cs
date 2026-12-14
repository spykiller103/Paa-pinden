using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public interface IRecipeRepo
    {
        Task<List<Recipe>> GetAllRecipesAsync();
        Task<Recipe> GetRecipeByIdAsync(int id);
        Task<Recipe> CreateRecipeAsync(Recipe recipe);
        Task DeleteRecipeAsync(int recipeId);
        Task ToggleLikeAsync(int recipeId, string userId);
        Task AddCommentAsync(Comment comment);
    }
}
