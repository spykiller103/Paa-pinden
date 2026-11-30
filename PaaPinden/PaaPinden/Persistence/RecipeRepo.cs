using PaaPinden.Models;

namespace PaaPinden.Persistence
{
    public class RecipeRepo : IRecipeRepo
    {
        private List<Recipe> listOfRecipes;

        public Task CreateRecipeAsync(Recipe recipe)
        {
            throw new NotImplementedException();
        }

        public Task DeleteRecipeAsync(Recipe recipe)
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
    }
}
