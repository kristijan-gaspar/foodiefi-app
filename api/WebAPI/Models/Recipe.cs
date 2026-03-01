using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models;

[Table("Recipe")]
public partial class Recipe
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Title { get; set; } = null!;

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    [Column(TypeName = "text")]
    public string? Instructions { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    public int UserId { get; set; }

    public double? AverageRating { get; set; }

    [InverseProperty("Recipe")]
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    [InverseProperty("Recipe")]
    public virtual ICollection<Like> Likes { get; set; } = new List<Like>();

    [InverseProperty("Recipe")]
    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    [InverseProperty("Recipe")]
    public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();

    [ForeignKey("UserId")]
    [InverseProperty("Recipes")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("RecipeId")]
    [InverseProperty("Recipes")]
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
}
