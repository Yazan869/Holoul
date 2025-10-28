using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Holoul.Models;

public partial class HoloulContext : DbContext
{
    public HoloulContext()
    {
    }

    public HoloulContext(DbContextOptions<HoloulContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aisolution> Aisolutions { get; set; }

    public virtual DbSet<AisolutionImage> AisolutionImages { get; set; }

    public virtual DbSet<AisolutionStep> AisolutionSteps { get; set; }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<Category> Categorys { get; set; }

    public virtual DbSet<FeedBack> FeedBacks { get; set; }

    public virtual DbSet<Problem> Problems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server= (localdb)\\MSSQLLocalDB;Database= Holoul;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aisolution>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_AISettings");

            entity.ToTable("AISolution ");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CatigoryId).HasColumnName("CatigoryID");
            entity.Property(e => e.YouTubeVideoUrl)
                .HasMaxLength(500)
                .HasColumnName("YouTubeVideoURL");

            entity.HasOne(d => d.Catigory).WithMany(p => p.Aisolutions)
                .HasForeignKey(d => d.CatigoryId)
                .HasConstraintName("FK_AISolution _Categorys");
        });

        modelBuilder.Entity<AisolutionImage>(entity =>
        {
            entity.ToTable("AisolutionImage");

            entity.HasOne(d => d.Aisolution).WithMany(p => p.AisolutionImages)
                .HasForeignKey(d => d.AisolutionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AisolutionImage_AISolution ");
        });

        modelBuilder.Entity<AisolutionStep>(entity =>
        {
            entity.HasKey(e => e.StepId);

            entity.ToTable("AISolutionSteps");

            entity.HasIndex(e => e.ProblemId, "IX_AISolutionSteps_ProblemID");

            entity.Property(e => e.StepId).HasColumnName("StepID");
            entity.Property(e => e.ProblemId).HasColumnName("ProblemID");

            entity.HasOne(d => d.Problem).WithMany(p => p.AisolutionSteps).HasForeignKey(d => d.ProblemId);
        });

        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedName] IS NOT NULL)");

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedUserName] IS NOT NULL)");

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.ProviderKey).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
        });

        modelBuilder.Entity<FeedBack>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Subject).HasMaxLength(200);
        });

        modelBuilder.Entity<Problem>(entity =>
        {
            entity.HasIndex(e => e.CategoryId, "IX_Problems_CategoryID");

            entity.Property(e => e.ProblemId).HasColumnName("ProblemID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.YouTubeVideoUrl).HasColumnName("YouTubeVideoURL");

            entity.HasOne(d => d.Category).WithMany(p => p.Problems).HasForeignKey(d => d.CategoryId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
