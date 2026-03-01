using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models;

[Table("User")]
[Index("Email", Name = "UQ__User__A9D1053425E90538", IsUnique = true)]
public partial class User
{
    [Key]
    public int Id { get; set; }

    [StringLength(256)]
    public string Email { get; set; } = null!;

    [StringLength(50)]
    public string Username { get; set; } = null!;

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(256)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(256)]
    public string PasswordSalt { get; set; } = null!;

    public double? Height { get; set; }

    public double? Weight { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    [StringLength(500)]
    public string? ProfilePictureUrl { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    [InverseProperty("User")]
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();

    [InverseProperty("User")]
    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    [InverseProperty("User")]
    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();

    [ForeignKey("FollowerId")]
    [InverseProperty("Followers")]
    public virtual ICollection<User> Followeds { get; set; } = new List<User>(); // Users that this user follows

    [ForeignKey("FollowedId")]
    [InverseProperty("Followeds")]
    public virtual ICollection<User> Followers { get; set; } = new List<User>(); // Users that follow this user
}
