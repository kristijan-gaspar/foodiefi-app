namespace WebAPI.DTOs
{
    public class RecipeFilterParams
    {
        public string? Category { get; set; } // Category name to filter recipes
        public double? MinCalories { get; set; }
        public double? MaxCalories { get; set; }
        public string? SortBy { get; set; } // "rating", "likes"
    }
}
