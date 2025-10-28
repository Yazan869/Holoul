using Holoul.Areas.Identity.Data;
using Holoul.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace Holoul.Areas.Identity.Data;

public class EDbContext : IdentityDbContext<HoloulUser, IdentityRole, string>
{
    public EDbContext(DbContextOptions<EDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aisolution> Aisolutions { get; set; }

    public virtual DbSet<AisolutionStep> AisolutionSteps { get; set; }

    public virtual DbSet<Category> Categorys { get; set; }

    public virtual DbSet<FeedBack> FeedBacks { get; set; }

    public virtual DbSet<Problem> Problems { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<FeedBack>()
            .HasKey(f => f.Id);

        builder.Entity<FeedBack>()
            .Property(f => f.Id)
            .HasMaxLength(36);

        builder.Entity<Aisolution>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_AISettings");

            entity.ToTable("AISolution ");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CatigoryId).HasColumnName("CatigoryID");
            entity.Property(e => e.Promot)
                .HasMaxLength(200)
                .HasColumnName("Promot");
            entity.Property(e => e.YouTubeVideoUrl)
                .HasMaxLength(500)
                .HasColumnName("YouTubeVideoURL");
        });

        builder.Entity<AisolutionStep>(entity =>
        {
            entity.HasKey(e => e.StepId);

            entity.ToTable("AISolutionSteps");

            entity.HasIndex(e => e.ProblemId, "IX_AISolutionSteps_ProblemID");

            entity.Property(e => e.StepId).HasColumnName("StepID");
            entity.Property(e => e.ProblemId).HasColumnName("ProblemID");

            entity.HasOne(d => d.Problem).WithMany(p => p.AisolutionSteps).HasForeignKey(d => d.ProblemId);
        });


        builder.Entity<Category>(entity =>
        {
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
        });

        builder.Entity<FeedBack>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Subject).HasMaxLength(200);
        });

        builder.Entity<Problem>(entity =>
        {
            entity.HasIndex(e => e.CategoryId, "IX_Problems_CategoryID");

            entity.Property(e => e.ProblemId).HasColumnName("ProblemID");
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.YouTubeVideoUrl).HasColumnName("YouTubeVideoURL");

            entity.HasOne(d => d.Category).WithMany(p => p.Problems).HasForeignKey(d => d.CategoryId);
        });

        builder.ApplyConfiguration(new ApplicationUserEntityConfiguration());
    }
}

public class ApplicationUserEntityConfiguration : IEntityTypeConfiguration<HoloulUser>
{
    public void Configure(EntityTypeBuilder<HoloulUser> builder)
    {
        builder.Property(x => x.FirstName).HasMaxLength(50);
        builder.Property(x => x.LastName).HasMaxLength(50);
    }
}