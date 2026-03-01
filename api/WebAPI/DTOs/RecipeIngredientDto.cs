using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs
{
    public class RecipeIngredientDto
    {
        [Required(ErrorMessage = "Please provide a name for the ingredient.")]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Please provide a quantity for the ingredient.")]
        [Range(0.01, double.MaxValue)]
        public double? Quantity { get; set; }

        [Required(ErrorMessage = "Please provide a unit for the ingredient.")]
        [MaxLength(50)]
        public string Unit { get; set; } = null!;

        [Required(ErrorMessage = "Please provide a serving size.")]
        [Range(0.01, 10000)]
        public decimal Serving { get; set; }

        [Required(ErrorMessage = "Please provide calories per serving.")]
        [Range(0, 10000)]
        public decimal CaloriesPerServing { get; set; }
    }
}
