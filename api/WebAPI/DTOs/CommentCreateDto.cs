using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs
{
    public class CommentCreateDto
    {
        [Required(ErrorMessage = "Textarea cannot be empty.")]
        [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
        [DataType(DataType.MultilineText)]
        public string Text { get; set; } = null!;
    }
}
