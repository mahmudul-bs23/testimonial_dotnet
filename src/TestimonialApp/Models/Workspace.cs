using System.ComponentModel.DataAnnotations;

namespace TestimonialApp.Models;

public class Workspace
{
    public int Id { get; set; }

    [Required, MaxLength(450)]
    public string OwnerUserId { get; set; } = "";

    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    [Required, MaxLength(50)]
    public string Slug { get; set; } = "";

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(260)]
    public string? LogoPath { get; set; }

    [MaxLength(7)]
    public string? BrandColor { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<Testimonial> Testimonials { get; set; } = [];

    public const string DefaultBrandColor = "#5b4fe9";
    public string EffectiveBrandColor => string.IsNullOrWhiteSpace(BrandColor) ? DefaultBrandColor : BrandColor;
}
