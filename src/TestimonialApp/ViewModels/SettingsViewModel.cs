using System.ComponentModel.DataAnnotations;

namespace TestimonialApp.ViewModels;

public class SettingsViewModel
{
    public static readonly string[] ReservedSlugs =
        ["admin", "api", "dashboard", "collect", "wall", "embed", "identity", "account", "login", "register", "settings", "uploads"];

    [Required, StringLength(100, MinimumLength = 2)]
    [Display(Name = "Business / project name")]
    public string Name { get; set; } = "";

    [Required, StringLength(50, MinimumLength = 3)]
    [RegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$",
        ErrorMessage = "Use lowercase letters, numbers and single hyphens (e.g. acme-coffee).")]
    [Display(Name = "URL slug")]
    public string Slug { get; set; } = "";

    [StringLength(500)]
    [Display(Name = "Short description")]
    public string? Description { get; set; }

    [RegularExpression("^#[0-9a-fA-F]{6}$", ErrorMessage = "Brand color must be a hex color like #5b4fe9.")]
    [Display(Name = "Brand color")]
    public string? BrandColor { get; set; }

    [Display(Name = "Logo (PNG, JPG or WebP, max 1 MB)")]
    public IFormFile? Logo { get; set; }

    [Display(Name = "Remove current logo")]
    public bool RemoveLogo { get; set; }

    // Display-only (never read from the form)
    public string? CurrentLogoPath { get; set; }
    public bool IsNew { get; set; }
}
