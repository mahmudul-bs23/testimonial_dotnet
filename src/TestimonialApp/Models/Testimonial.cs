using System.ComponentModel.DataAnnotations;

namespace TestimonialApp.Models;

public enum TestimonialStatus
{
    Pending = 0,
    Published = 1,
    Rejected = 2
}

public class Testimonial
{
    public int Id { get; set; }

    public int WorkspaceId { get; set; }
    public Workspace? Workspace { get; set; }

    [Required, MaxLength(2000)]
    public string Text { get; set; } = "";

    [Required, MaxLength(100)]
    public string SubmitterName { get; set; } = "";

    [MaxLength(256)]
    public string? SubmitterEmail { get; set; }

    [MaxLength(100)]
    public string? SubmitterRole { get; set; }

    [MaxLength(100)]
    public string? SubmitterCompany { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    public bool ConsentToDisplay { get; set; }

    public TestimonialStatus Status { get; set; } = TestimonialStatus.Pending;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }

    /// <summary>Publishing requires the submitter's consent.</summary>
    public bool CanPublish => ConsentToDisplay;

    /// <summary>Publishes the testimonial if consent was given. Returns false (and changes nothing) otherwise.</summary>
    public bool TryPublish(DateTime utcNow)
    {
        if (!CanPublish) return false;
        Status = TestimonialStatus.Published;
        PublishedAt ??= utcNow;
        UpdatedAt = utcNow;
        return true;
    }

    public void Reject(DateTime utcNow)
    {
        Status = TestimonialStatus.Rejected;
        PublishedAt = null;
        UpdatedAt = utcNow;
    }
}
