using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TestimonialApp.Data;
using TestimonialApp.Models;
using TestimonialApp.Services;
using TestimonialApp.ViewModels;

namespace TestimonialApp.Controllers;

/// <summary>Public testimonial submission form: /collect/{slug}. No login required.</summary>
[Route("collect/{slug}")]
public class CollectionController(ApplicationDbContext db, WorkspaceService workspaces) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string slug)
    {
        var page = await LoadPageAsync(slug);
        if (page is null) return NotFound();
        return View(new PublicSubmissionViewModel { Page = page });
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("submissions")]
    public async Task<IActionResult> Index(string slug, [Bind("Text,Name,Role,Company,Rating,Email,Consent,Website")] PublicSubmissionViewModel model)
    {
        var workspace = await workspaces.GetBySlugAsync(slug);
        if (workspace is null) return NotFound();

        // Honeypot filled → almost certainly a bot. Pretend success, store nothing.
        if (!string.IsNullOrEmpty(model.Website))
            return RedirectToAction(nameof(Thanks), new { slug = workspace.Slug });

        if (!ModelState.IsValid)
        {
            model.Page = ToPage(workspace);
            return View(model);
        }

        var now = DateTime.UtcNow;
        db.Testimonials.Add(new Testimonial
        {
            WorkspaceId = workspace.Id, // from the slug lookup, never from the form
            Text = model.Text.Trim(),
            SubmitterName = model.Name.Trim(),
            SubmitterRole = Clean(model.Role),
            SubmitterCompany = Clean(model.Company),
            SubmitterEmail = Clean(model.Email),
            Rating = model.Rating,
            ConsentToDisplay = model.Consent,
            Status = TestimonialStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        });
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Thanks), new { slug = workspace.Slug });
    }

    [HttpGet("thanks")]
    public async Task<IActionResult> Thanks(string slug)
    {
        var page = await LoadPageAsync(slug);
        if (page is null) return NotFound();
        return View(page);
    }

    private async Task<PublicWallViewModel?> LoadPageAsync(string slug)
    {
        var workspace = await workspaces.GetBySlugAsync(slug);
        return workspace is null ? null : ToPage(workspace);
    }

    private PublicWallViewModel ToPage(Workspace w)
    {
        ViewData["BrandColor"] = w.EffectiveBrandColor;
        return new PublicWallViewModel
        {
            Name = w.Name,
            Slug = w.Slug,
            Description = w.Description,
            LogoPath = w.LogoPath,
            BrandColor = w.EffectiveBrandColor
        };
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
