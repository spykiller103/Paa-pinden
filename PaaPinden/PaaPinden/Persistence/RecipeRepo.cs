using Microsoft.EntityFrameworkCore;
using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public class RecipeRepo : IRecipeRepo
    {
        private readonly PaaPindenContext _context;

        public RecipeRepo(PaaPindenContext context)
        {
            _context = context;
        }

        public Task CreateRecipeAsync(Recipe recipe)
        {
            throw new NotImplementedException();
        }

        public Task DeleteRecipeAsync(int recipeId)
        {
            throw new NotImplementedException();
        }

        public Task<List<Recipe>> GetAllRecipesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Recipe> GetRecipeByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task ToggleLikeAsync(int recipeId, string userId)
        {
            Recipe? recipe = await GetRecipeByIdAsync(recipeId);

            if (recipe == null) return;

            ApplicationUser? user = await _context.Users.FindAsync(userId);

            if (user == null) return;

            ApplicationUser? existingLike = recipe.LikedBy.FirstOrDefault(u => u.Id == userId);

            if (existingLike != null)
            {
                recipe.LikedBy.Remove(existingLike);
            }
            else
            {
                recipe.LikedBy.Add(user);
            }

            await _context.SaveChangesAsync();
        }


        public async Task AddCommentAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
        }
    }
}
