using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chattrix.Domain.Entities;

[Table("UserProfiles")]
public partial class UserProfile
{
    [Key]
    public int ProfileId { get; set; }

    public int UserId { get; set; }

    [Column(TypeName = "text")]
    public string? Bio { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal? Height { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal? Weight { get; set; }

    [StringLength(20)]
    public string? BodyType { get; set; }

    [StringLength(20)]
    public string? HairColor { get; set; }

    [StringLength(20)]
    public string? EyeColor { get; set; }

    [StringLength(20)]
    public string? Education { get; set; }

    [StringLength(100)]
    public string? Occupation { get; set; }

    [StringLength(100)]
    public string? Company { get; set; }

    [StringLength(20)]
    public string? AnnualIncome { get; set; }

    [StringLength(20)]
    public string? Smoking { get; set; }

    [StringLength(20)]
    public string? Drinking { get; set; }

    [StringLength(20)]
    public string? Religion { get; set; }

    [StringLength(20)]
    public string? PoliticalViews { get; set; }

    [StringLength(20)]
    public string? HasChildren { get; set; }

    [StringLength(20)]
    public string? WantChildren { get; set; }

    [Column(TypeName = "json")]
    public string? Languages { get; set; }

    [Column(TypeName = "json")]
    public string? Interests { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    // Relationships
    [ForeignKey("UserId")]
    [InverseProperty("UserProfile")]
    public virtual User User { get; set; } = null!;
}
