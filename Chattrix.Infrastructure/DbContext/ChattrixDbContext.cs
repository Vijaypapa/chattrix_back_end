using Chattrix.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;

namespace Chattrix.Infrastructure.DbContext;

public partial class ChattrixDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public ChattrixDbContext()
    {
    }

    public ChattrixDbContext(DbContextOptions<ChattrixDbContext> options)
        : base(options)
    {
    }

    // Dating website entities - 5 tables only
    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserProfile> UserProfiles { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<UserPhoto> UserPhotos { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("Server=127.0.0.1;Database=chattrix;Uid=root;Convert Zero Datetime=True;Connection Timeout=3600;Command Timeout=3600;Pooling=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Dating website entity configurations - 5 tables only
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.HasIndex(e => e.Email, "idx_email");
            entity.HasIndex(e => e.Username, "idx_username");
            entity.HasIndex(e => new { e.Gender, e.InterestedIn }, "idx_gender_interested");
            entity.HasIndex(e => e.LocationId, "idx_location");
            entity.HasIndex(e => new { e.IsActive, e.LastActive }, "idx_active");

            entity.HasOne(d => d.Location).WithMany(p => p.Users).HasForeignKey(d => d.LocationId);
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.ProfileId).HasName("PRIMARY");

            entity.HasIndex(e => e.UserId, "idx_userid");

            entity.HasOne(d => d.User).WithOne(p => p.UserProfile)
                .HasForeignKey<UserProfile>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.LocationId).HasName("PRIMARY");

            entity.HasIndex(e => new { e.City, e.State }, "idx_city_state");
            entity.HasIndex(e => new { e.Latitude, e.Longitude }, "idx_coordinates");
        });

        modelBuilder.Entity<UserPhoto>(entity =>
        {
            entity.HasKey(e => e.PhotoId).HasName("PRIMARY");

            entity.HasIndex(e => e.UserId, "idx_userid");
            entity.HasIndex(e => e.IsPrimary, "idx_primary");
            entity.HasIndex(e => e.OrderIndex, "idx_order");

            entity.HasOne(d => d.User).WithMany(p => p.UserPhotos)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PRIMARY");

            entity.HasIndex(e => e.SenderId, "idx_sender");
            entity.HasIndex(e => e.ReceiverId, "idx_receiver");
            entity.HasIndex(e => e.SentAt, "idx_sent_at");
            entity.HasIndex(e => e.IsRead, "idx_read");

            entity.HasOne(d => d.Sender).WithMany(p => p.Messages)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Receiver).WithMany(p => p.ReceivedMessages)
                .HasForeignKey(d => d.ReceiverId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
