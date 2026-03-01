using WebAPI.DTOs;

namespace WebAPI.Interfaces
{
    public interface IRecipeService
    {
        Task<IEnumerable<RecipeDto>> GetAllRecipesAsync(int? userId, RecipeFilterParams? filter);
        Task<RecipeDto?> GetRecipeByIdAsync(int recipeId, int? userId);
        Task<IEnumerable<RecipeDto>> GetRecipesByUserIdAsync(int userId); // recipes by userId 
        Task<IEnumerable<RecipeDto>> GetMyRecipesAsync(int userId);
        Task<RecipeDto> CreateRecipeAsync(int userId, CreateRecipeDto dto);
        Task<bool> UpdateRecipeAsync(int recipeId, UpdateRecipeDto dto);
        Task<bool> DeleteRecipeAsync(int recipeId);

        public Task<string> UploadRecipeImageAsync(int recipeId, IFormFile file); // Postavi sliku recepta
        public Task<bool> RemoveRecipeImageAsync(int recipeId); // Ukloni sliku recepta

        // Interakcije korisnika 
        Task<bool> AddCommentAsync(int recipeId, int userId, CommentCreateDto dto);
        Task<bool> DeleteCommentAsync(int commentId, int userId);
        Task<int> LikeRecipeAsync(int recipeId, int userId);
        Task<int> DislikeRecipeAsync(int recipeId, int userId);
        Task<double> RateRecipeAsync(int recipeId, int userId, RatingDto dto);

        // Recepti koje je korisnik lajkao ili od praćenih korisnika 
        Task<IEnumerable<RecipeDto>> GetLikedRecipesAsync(int userId);
        Task<IEnumerable<RecipeDto>> GetFollowedUsersRecipesAsync(int userId);


        // Pomoćne metode za UI 
        Task<List<CategoryDto>> GetAllCategoriesAsync();
        Task<List<string>> GetAllIngredientsAsync();

    }
}
