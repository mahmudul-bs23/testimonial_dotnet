using System.ComponentModel.DataAnnotations;

namespace TestimonialApp.ViewModels;

/// <summary>Public collection form. Contains only fields a visitor may set (no status/workspace).</summary>
public class PublicSubmissionViewModel
{
    [Required(ErrorMessage = "Please write your testimonial.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Please write between 10 and 2000 characters.")]
    [Display(Name = "Your testimonial")]
    public string Text { get; set; } = "";

    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(100)]
    [Display(Name = "Your name")]
    public string Name { get; set; } = "";

    [StringLength(100)]
    [Display(Name = "Job title")]
    public string? Role { get; set; }

    [StringLength(100)]
    public string? Company { get; set; }

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int? Rating { get; set; }

    [EmailAddress, StringLength(256)]
    [Display(Name = "Email (private, never shown)")]
    public string? Email { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Please give permission to display your testimonial.")]
    [Display(Name = "I give permission to display this testimonial publicly.")]
    public bool Consent { get; set; }

    /// <summary>Honeypot: hidden from humans. Bots that fill it are silently ignored.</summary>
    public string? Website { get; set; }

    // Display-only workspace info (never bound from the form)
    public PublicWallViewModel? Page { get; set; }
}
