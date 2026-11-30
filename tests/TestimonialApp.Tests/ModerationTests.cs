using System.ComponentModel.DataAnnotations;
using TestimonialApp.Models;
using TestimonialApp.ViewModels;

namespace TestimonialApp.Tests;

public class ModerationTests
{
    private static readonly DateTime Now = new(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void TryPublish_without_consent_is_refused_and_changes_nothing()
    {
        var t = new Testimonial { ConsentToDisplay = false, Status = TestimonialStatus.Pending };

        var ok = t.TryPublish(Now);

        Assert.False(ok);
        Assert.Equal(TestimonialStatus.Pending, t.Status);
        Assert.Null(t.PublishedAt);
    }

    [Fact]
    public void TryPublish_with_consent_publishes_and_sets_PublishedAt()
    {
        var t = new Testimonial { ConsentToDisplay = true, Status = TestimonialStatus.Pending };

        var ok = t.TryPublish(Now);

        Assert.True(ok);
        Assert.Equal(TestimonialStatus.Published, t.Status);
        Assert.Equal(Now, t.PublishedAt);
        Assert.Equal(Now, t.UpdatedAt);
    }

    [Fact]
    public void Reject_unpublishes()
    {
        var t = new Testimonial { ConsentToDisplay = true };
        t.TryPublish(Now);

        t.Reject(Now.AddHours(1));

        Assert.Equal(TestimonialStatus.Rejected, t.Status);
        Assert.Null(t.PublishedAt);
    }

    [Theory]
    [InlineData("acme-coffee", true)]
    [InlineData("abc", true)]
    [InlineData("a1-b2-c3", true)]
    [InlineData("Acme", false)]
    [InlineData("ab", false)]
    [InlineData("has space", false)]
    [InlineData("-leading", false)]
    [InlineData("double--hyphen", false)]
    [InlineData("<script>", false)]
    public void Slug_format_validation(string slug, bool valid)
    {
        var model = new SettingsViewModel { Name = "Acme", Slug = slug };
        Assert.Equal(valid, IsValid(model));
    }

    [Theory]
    [InlineData("#5b4fe9", true)]
    [InlineData(null, true)]
    [InlineData("red", false)]
    [InlineData("#fff", false)]
    [InlineData("#5b4fe9;background:url(x)", false)]
    public void Brand_color_must_be_hex(string? color, bool valid)
    {
        var model = new SettingsViewModel { Name = "Acme", Slug = "acme", BrandColor = color };
        Assert.Equal(valid, IsValid(model));
    }

    [Fact]
    public void Public_submission_requires_consent()
    {
        var model = new PublicSubmissionViewModel { Text = "Great service overall!", Name = "Ann", Consent = false };
        Assert.False(IsValid(model));
        model.Consent = true;
        Assert.True(IsValid(model));
    }

    private static bool IsValid(object model) =>
        Validator.TryValidateObject(model, new ValidationContext(model), [], validateAllProperties: true);
}
