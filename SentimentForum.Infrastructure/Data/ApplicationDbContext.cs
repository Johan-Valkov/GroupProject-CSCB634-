using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SentimentForum.Core.Models;

namespace SentimentForum.Infrastructure.Data;

/// <summary>
/// EF Core database context. Inherits from IdentityDbContext so
/// Identity tables (AspNetUsers, AspNetRoles, etc.) are managed
/// automatically alongside our custom Comments table.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Comment>(entity =>
        {
            entity.HasOne(c => c.Author)
                  .WithMany()
                  .HasForeignKey(c => c.AuthorId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.Property(c => c.Text)
                  .IsRequired()
                  .HasMaxLength(2000);
        });
    }
}