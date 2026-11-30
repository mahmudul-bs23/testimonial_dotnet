using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TestimonialApp.Models;

namespace TestimonialApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Workspace>(e =>
        {
            e.HasIndex(w => w.Slug).IsUnique();
            e.HasIndex(w => w.OwnerUserId).IsUnique(); // one workspace per user
            e.HasOne<IdentityUser>()
                .WithOne()
                .HasForeignKey<Workspace>(w => w.OwnerUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Testimonial>(e =>
        {
            e.HasOne(t => t.Workspace)
                .WithMany(w => w.Testimonials)
                .HasForeignKey(t => t.WorkspaceId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(t => new { t.WorkspaceId, t.Status });
        });
    }
}
