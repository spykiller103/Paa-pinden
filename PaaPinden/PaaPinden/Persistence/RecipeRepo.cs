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

        public async Task<Recipe> CreateRecipeAsync(Recipe recipe)
        {
            await _context.Recipes.AddAsync(recipe);
            await _context.SaveChangesAsync();

            return recipe;
        }

        public async Task DeleteRecipeAsync(int recipeId)
        {
            Recipe? recipe = await _context.Recipes.FindAsync(recipeId);

            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Recipe>> GetAllRecipesAsync()
        {
            return await _context.Recipes
                .Include(p => p.ApplicationUser)
                .Include(p => p.LikedBy)
                .Include(p => p.Comments)
                .ThenInclude(c => c.ApplicationUser)
                .OrderByDescending(p => p.PostDate)
                 .ToListAsync();
        }

        public async Task<Recipe> GetRecipeByIdAsync(int id)
        {
            return await _context.Recipes
                .Include(p => p.ApplicationUser)
                .Include(p => p.LikedBy)
                .Include(p => p.Comments)
                .ThenInclude(c => c.ApplicationUser)
                .FirstOrDefaultAsync(p => p.Id == id);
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
