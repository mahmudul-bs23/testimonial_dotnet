namespace TestimonialApp.ViewModels;

/// <summary>Public-safe testimonial. Deliberately has no email or status fields.</summary>
public class PublicTestimonialViewModel
{
    public string Text { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Role { get; set; }
    public string? Company { get; set; }
    public int? Rating { get; set; }
    public DateTime Date { get; set; }

    public string? RoleLine =>
        (Role, Company) switch
        {
            ({ Length: > 0 } r, { Length: > 0 } c) => $"{r}, {c}",
            ({ Length: > 0 } r, _) => r,
            (_, { Length: > 0 } c) => c,
            _ => null
        };
}

public class PublicWallViewModel
{
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string? Description { get; set; }
    public string? LogoPath { get; set; }
    public string BrandColor { get; set; } = "";
    public List<PublicTestimonialViewModel> Testimonials { get; set; } = [];
}
