using Microsoft.EntityFrameworkCore;
using TestimonialApp.Data;
using TestimonialApp.Models;
using TestimonialApp.Services;
using TestimonialApp.ViewModels;

namespace TestimonialApp.Tests;

public class PublicTestimonialsTests
{
    private static ApplicationDbContext NewDb() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);

    private static Testimonial Make(Workspace w, string text, TestimonialStatus status, bool consent) => new()
    {
        Workspace = w,
        Text = text,
        SubmitterName = "Ann",
        SubmitterEmail = "secret@private.test",
        Rating = 5,
        ConsentToDisplay = consent,
        Status = status,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow,
        PublishedAt = status == TestimonialStatus.Published ? DateTime.UtcNow : null
    };

    [Fact]
    public async Task GetPublicTestimonialsAsync_returns_only_published_with_consent_from_the_workspace()
    {
        using var db = NewDb();
        var mine = new Workspace { OwnerUserId = "u1", Name = "Mine", Slug = "mine" };
        var other = new Workspace { OwnerUserId = "u2", Name = "Other", Slug = "other" };
        db.Testimonials.AddRange(
            Make(mine, "published-consent", TestimonialStatus.Published, consent: true),
            Make(mine, "published-no-consent", TestimonialStatus.Published, consent: false),
            Make(mine, "pending", TestimonialStatus.Pending, consent: true),
            Make(mine, "rejected", TestimonialStatus.Rejected, consent: true),
            Make(other, "other-workspace", TestimonialStatus.Published, consent: true));
        await db.SaveChangesAsync();

        var result = await new WorkspaceService(db).GetPublicTestimonialsAsync(mine.Id);

        var single = Assert.Single(result);
        Assert.Equal("published-consent", single.Text);
        Assert.Equal("Ann", single.Name);
    }

    [Fact]
    public void PublicTestimonialViewModel_has_no_email_property()
    {
        var names = typeof(PublicTestimonialViewModel).GetProperties().Select(p => p.Name);
        Assert.DoesNotContain(names, n => n.Contains("Email", StringComparison.OrdinalIgnoreCase));
    }
}
