using System.ComponentModel.DataAnnotations;
using WebAPI.Attributes;

namespace WebAPI.DTOs
{
    public class UpdateUserDto
    {
        [Required]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 20 characters long.")]
        public string Username { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Name must be at most 100 characters.")]
        public string? Name { get; set; }

        [Range(50, 300, ErrorMessage = "Height must be between 50cm and 300cm.")]
        public double? Height { get; set; }

        [Range(20, 300, ErrorMessage = "Weight must be between 20kg and 300kg.")]
        public double? Weight { get; set; }

        [CustomDateValidation(ErrorMessage = "Date of birth cannot be in the future.")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
    }

}
