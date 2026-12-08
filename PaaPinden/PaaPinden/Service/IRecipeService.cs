using PaaPinden.DTO;
using PaaPinden.Models;

namespace PaaPinden.Service
{
    public interface IRecipeService
    {
        Task CreateRecipeAsync(RecipeDTO dto);
        Task DeleteRecipeAsync(int recipeId);
        Task<Recipe?> GetRecipeByIdAsync(int recipeId);
        Task ToggleLikeAsync(int recipeId);
        Task AddCommentAsync(int recipeId, string text);
    }
}
