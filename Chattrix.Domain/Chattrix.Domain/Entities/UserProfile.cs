using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chattrix.Domain.Chattrix.Domain.Entities;

[Index("UserId", Name = "idx_userid")]
public partial class UserProfile
{
    [Key]
    public int ProfileId { get; set; }

    public int UserId { get; set; }

    public string? Bio { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? Height { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? Weight { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? BodyType { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? HairColor { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? EyeColor { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Education { get; set; }

    [StringLength(100)]
    public string? Occupation { get; set; }

    [StringLength(100)]
    public string? Company { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AnnualIncome { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Smoking { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Drinking { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Religion { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PoliticalViews { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? HasChildren { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? WantChildren { get; set; }

    public string? Languages { get; set; }

    public string? Interests { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserProfiles")]
    public virtual User User { get; set; } = null!;
}
