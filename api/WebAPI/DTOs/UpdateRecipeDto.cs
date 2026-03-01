using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs
{
    public class UpdateRecipeDto
    {
        [MaxLength(100)]
        public string? Title { get; set; }

        public string? Instructions { get; set; }

        [MinLength(1, ErrorMessage = "Please provide at least one category for the recipe.")]
        public List<int>? CategoryIds { get; set; } = new();

        [MinLength(1, ErrorMessage = "Please provide at least one ingredient for the recipe.")]
        public List<RecipeIngredientDto>? Ingredients { get; set; } = new();
    }
}
