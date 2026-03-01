using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Models;

[Table("Comment")]
public partial class Comment
{
    [Key]
    public int Id { get; set; }

    [StringLength(1000)]
    public string Text { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    public int UserId { get; set; }

    public int RecipeId { get; set; }

    [ForeignKey("RecipeId")]
    [InverseProperty("Comments")]
    public virtual Recipe Recipe { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Comments")]
    public virtual User User { get; set; } = null!;
}
