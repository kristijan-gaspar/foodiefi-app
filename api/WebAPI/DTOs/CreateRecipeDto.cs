using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs
{
    public class CreateRecipeDto
    {

        [Required(ErrorMessage = "Please provide a title for the recipe.")]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Please provide a description for the recipe.")]
        [MaxLength(1000)]
        [DataType(DataType.MultilineText)]
        public string? Instructions { get; set; }

        [Required(ErrorMessage = "Please provide at least one category for the recipe.")]
        [MinLength(1)]
        public List<int> CategoryIds { get; set; } = new();

        [Required(ErrorMessage = "Please provide at least one ingredient for the recipe.")]
        [MinLength(1)]
        public List<RecipeIngredientDto> Ingredients { get; set; } = new();

    }
}
