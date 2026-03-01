using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models;

[Table("Like")]
public partial class Like
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; } // User who liked the recipe

    public int RecipeId { get; set; } // Recipe that was liked

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [ForeignKey("RecipeId")]
    [InverseProperty("Likes")]
    public virtual Recipe Recipe { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Likes")]
    public virtual User User { get; set; } = null!;
}
