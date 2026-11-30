using System.ComponentModel.DataAnnotations;
using TestimonialApp.Models;

namespace TestimonialApp.ViewModels;

/// <summary>Row in the dashboard testimonials table / recent list.</summary>
public class TestimonialListItemViewModel
{
    public int Id { get; set; }
    public string SubmitterName { get; set; } = "";
    public string Text { get; set; } = "";
    public int? Rating { get; set; }
    public bool ConsentToDisplay { get; set; }
    public TestimonialStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class TestimonialListViewModel
{
    public TestimonialStatus? Filter { get; set; }
    public string? Search { get; set; }
    public List<TestimonialListItemViewModel> Items { get; set; } = [];
    public Dictionary<string, int> Counts { get; set; } = [];
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
}

/// <summary>
/// Details + edit form for the owner. Only the editable public fields are bound on POST
/// (see [Bind] in the controller); status, consent, email and timestamps are display-only.
/// </summary>
public class TestimonialEditViewModel
{
    public int Id { get; set; }

    [Required, StringLength(2000, MinimumLength = 2)]
    [Display(Name = "Testimonial text")]
    public string Text { get; set; } = "";

    [Required, StringLength(100)]
    [Display(Name = "Name")]
    public string SubmitterName { get; set; } = "";

    [StringLength(100)]
    [Display(Name = "Job title")]
    public string? SubmitterRole { get; set; }

    [StringLength(100)]
    [Display(Name = "Company")]
    public string? SubmitterCompany { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    // Display-only
    public string? SubmitterEmail { get; set; }
    public bool ConsentToDisplay { get; set; }
    public TestimonialStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
}
