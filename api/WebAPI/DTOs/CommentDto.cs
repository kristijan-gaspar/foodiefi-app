using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs
{
    public class CommentDto
    {
        public int Id { get; set; }
        public string AuthorUsername { get; set; } = null!;
        public int AuthorId { get; set; }
        public string Text { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }

    }
}
