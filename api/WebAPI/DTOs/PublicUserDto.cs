namespace WebAPI.DTOs
{
    public class PublicUserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string? ProfilePictureUrl { get; set; }
    }
}
