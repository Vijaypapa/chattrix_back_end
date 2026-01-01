using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Chattrix.Domain.Chattrix.Domain.Entities;

[Index("Username", Name = "UQ__Users__536C85E4F58D767A", IsUnique = true)]
[Index("Email", Name = "UQ__Users__A9D1053452EBE175", IsUnique = true)]
[Index("IsActive", "LastActive", Name = "idx_active")]
[Index("Email", Name = "idx_email")]
[Index("Gender", "InterestedIn", Name = "idx_gender_interested")]
[Index("LocationId", Name = "idx_location")]
[Index("Username", Name = "idx_username")]
public partial class User
{
    [Key]
    public int UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Username { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string FirstName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string LastName { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Gender { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string InterestedIn { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? PhoneNumber { get; set; }

    public bool? IsEmailVerified { get; set; }

    public bool? IsPhoneVerified { get; set; }

    public bool? IsProfileComplete { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsPremium { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DeletedAt { get; set; }

    public int? LocationId { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserPhoto> UserPhotos { get; set; } = new List<UserPhoto>();

    [InverseProperty("User")]
    public virtual ICollection<UserProfile> UserProfiles { get; set; } = new List<UserProfile>();
}
