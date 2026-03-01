using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebAPI.DTOs;
using WebAPI.Interfaces;

namespace WebAPI.Controllers
{
    [Route("api/recipe")]
    [ApiController]
    public class RecipeController : ControllerBase
    {
        private readonly IRecipeService _recipeService;
        public RecipeController(IRecipeService recipeService)
        {
            _recipeService = recipeService;
        }

        private static int GetUserIdFromClaims(ClaimsPrincipal userClaims)
        {
            var userIdClaim = userClaims.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                throw new UnauthorizedAccessException("User not authenticated.");
            }
            return userId;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllRecipes([FromQuery] RecipeFilterParams? filter)
        {
            try
            {
                string userClaimId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                int? userId = userClaimId != null ? int.Parse(userClaimId) : null;

                var recipes = await _recipeService.GetAllRecipesAsync(userId, filter);
                return Ok(new { recipes, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching recipes.", Details = ex.Message, Success = false });
            }
        }

        [HttpGet("{recipeId}")]
        public async Task<IActionResult> GetRecipeById(int recipeId)
        {
            try
            {
                string userClaimId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                int? userId = userClaimId != null ? int.Parse(userClaimId) : null;

                var recipe = await _recipeService.GetRecipeByIdAsync(recipeId, userId);
                if (recipe == null)
                {
                    return NotFound(new { Message = "Recipe not found.", Success = false });
                }
                return Ok(new { recipe, Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching the recipe.", Details = ex.Message });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetRecipesByUserId(int userId)
        {
            try
            {
                var recipes = await _recipeService.GetRecipesByUserIdAsync(userId);
                return Ok(new { recipes, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching recipes by user.", Details = ex.Message, Success = false });
            }
        }

        [HttpGet("user")]
        [Authorize]
        public async Task<IActionResult> GetMyRecipes()
        {
            try
            {
                int userId = GetUserIdFromClaims(User);
                var recipes = await _recipeService.GetMyRecipesAsync(userId);
                return Ok(new { recipes, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching your recipes.", Details = ex.Message, Success = false });
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateRecipe([FromBody] CreateRecipeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                int userId = GetUserIdFromClaims(User);
                var recipe = await _recipeService.CreateRecipeAsync(userId, dto);
                return CreatedAtAction(nameof(GetRecipeById), new { recipeId = recipe.Id }, new { recipe, Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while creating the recipe.", Details = ex.Message, Success = false });
            }
        }

        [HttpPut("{recipeId}")]
        [Authorize]
        public async Task<IActionResult> UpdateRecipe(int recipeId, [FromBody] UpdateRecipeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                bool result = await _recipeService.UpdateRecipeAsync(recipeId, dto);
                if (!result)
                {
                    return NotFound(new { Message = "Recipe not found or update failed.", Success = false });
                }
                return Ok(new { Message = "Recipe updated successfully.", Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while updating the recipe.", Details = ex.Message, Success = false });
            }
        }

        [HttpDelete("{recipeId}")]
        [Authorize]
        public async Task<IActionResult> DeleteRecipe(int recipeId)
        {
            try
            {
                bool result = await _recipeService.DeleteRecipeAsync(recipeId);
                if (!result)
                {
                    return NotFound(new { Message = "Recipe not found or deletion failed.", Success = false });
                }
                return Ok(new { Message = "Recipe deleted successfully.", Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting the recipe.", Details = ex.Message, Success = false });
            }
        }

        [HttpPost("image")]
        [Authorize]
        public async Task<IActionResult> UploadRecipeImage(int recipeId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { Message = "Image file is required.", Success = false });
            }
            try
            {
                var imageUrl = await _recipeService.UploadRecipeImageAsync(recipeId, file);
                return Ok(new { Message = "Recipe image uploaded successfully.", ImageUrl = imageUrl, Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while uploading the image.", Details = ex.Message, Success = false });
            }

        }

        [HttpDelete("image")]
        [Authorize]
        public async Task<IActionResult> RemoveRecipeImage(int recipeId)
        {
            try
            {
                bool result = await _recipeService.RemoveRecipeImageAsync(recipeId);
                if (!result)
                {
                    return NotFound(new { Message = "Recipe not found or image deletion failed.", Success = false });
                }
                return Ok(new { Message = "Recipe image deleted successfully.", Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting the recipe image.", Details = ex.Message, Success = false });
            }
        }

        [HttpGet("followed")]
        [Authorize]
        public async Task<IActionResult> GetFollowedUsersRecipes()
        {
            try
            {
                int userId = GetUserIdFromClaims(User);
                var recipes = await _recipeService.GetFollowedUsersRecipesAsync(userId);
                return Ok(new { recipes, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching followed users' recipes.", Details = ex.Message, Success = false });
            }
        }

        [HttpGet("liked")]
        [Authorize]
        public async Task<IActionResult> GetLikedRecipes()
        {
            try
            {
                int userId = GetUserIdFromClaims(User);
                var recipes = await _recipeService.GetLikedRecipesAsync(userId);
                return Ok(new { recipes, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching liked recipes.", Details = ex.Message, Success = false });
            }
        }

        [HttpPost("comment")]
        [Authorize]
        public async Task<IActionResult> AddComment(int recipeId, [FromBody] CommentCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                int userId = GetUserIdFromClaims(User);
                bool result = await _recipeService.AddCommentAsync(recipeId, userId, dto);
                if (!result)
                {
                    return NotFound(new { Message = "Recipe not found or comment could not be added.", Success = false });
                }
                return Ok(new { Message = "Comment added successfully.", Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while adding the comment.", Details = ex.Message, Success = false });
            }
        }

        [HttpDelete("comment")]
        [Authorize]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            try
            {
                int userId = GetUserIdFromClaims(User);
                bool result = await _recipeService.DeleteCommentAsync(commentId, userId);
                if (!result)
                {
                    return NotFound(new { Message = "Comment not found or deletion failed.", Success = false });
                }
                return Ok(new { Message = "Comment deleted successfully.", Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting the comment.", Details = ex.Message, Success = false });
            }
        }

        [HttpPost("{recipeId}/like")]
        [Authorize]
        public async Task<IActionResult> LikeRecipe(int recipeId)
        {
            try
            {
                int userId = GetUserIdFromClaims(User);
                int result = await _recipeService.LikeRecipeAsync(recipeId, userId);

                return Ok(new { Message = "Recipe liked successfully.", NumberOfLikes = result, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while liking the recipe.", Details = ex.Message, Success = false });
            }
        }

        [HttpDelete("{recipeId}/like")]
        [Authorize]
        public async Task<IActionResult> DislikeRecipe(int recipeId)
        {
            try
            {
                int userId = GetUserIdFromClaims(User);
                int result = await _recipeService.DislikeRecipeAsync(recipeId, userId);

                return Ok(new { Message = "Recipe unliked successfully.", NumberOfLikes = result, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while unliking the recipe.", Details = ex.Message, Success = false });
            }
        }


        [HttpPost("{recipeId}/rate")]
        [Authorize]
        public async Task<IActionResult> RateRecipe(int recipeId, [FromBody] RatingDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                int userId = GetUserIdFromClaims(User);
                double rating = await _recipeService.RateRecipeAsync(recipeId, userId, dto);

                return Ok(new { Message = "Recipe rated successfully.", NewRating = rating, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while rating the recipe.", Details = ex.Message, Success = false });
            }
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categories = await _recipeService.GetAllCategoriesAsync();
                return Ok(new { categories, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching categories.", Details = ex.Message, Success = false });
            }
        }

        [HttpGet("ingredients")]
        [Authorize]
        public async Task<IActionResult> GetAllIngredients()
        {
            try
            {
                var ingredients = await _recipeService.GetAllIngredientsAsync();
                return Ok(new { ingredients, Success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching ingredients.", Details = ex.Message, Success = false });
            }
        }


    }
}
