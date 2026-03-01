namespace WebAPI.DTOs
{
    public class RecipeDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public string? Instructions { get; set; }
        public string AuthorUsername { get; set; } = null!;
        public int AuthorId { get; set; }
        public double? AverageRating { get; set; }
        public DateTime? CreatedAt { get; set; }
        public double TotalCalories { get; set; } 

        public int NumberOfLikes { get; set; } = 0;

        public bool IsLikedByUser { get; set; } = false;

        public List<CategoryDto> Categories { get; set; } = new();
        public List<RecipeIngredientDto> Ingredients { get; set; } = new();

        public List<CommentDto> Comments { get; set; } = new();
    }
}
