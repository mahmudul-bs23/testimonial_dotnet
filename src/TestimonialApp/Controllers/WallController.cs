using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestimonialApp.Models;
using TestimonialApp.Services;
using TestimonialApp.ViewModels;

namespace TestimonialApp.Controllers;

/// <summary>Public testimonial wall: /wall/{slug}. Shows only published + consented testimonials.</summary>
[AllowAnonymous]
[Route("wall/{slug}")]
public class WallController(WorkspaceService workspaces) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string slug)
    {
        var model = await LoadWallAsync(workspaces, slug, ViewData);
        if (model is null) return NotFound();
        return View(model);
    }

    /// <summary>
    /// Builds the public wall model for a slug (null if unknown) and sets the branding/SEO ViewData.
    /// Shared with the embed endpoint so both always use the same public-only query.
    /// </summary>
    internal static async Task<PublicWallViewModel?> LoadWallAsync(
        WorkspaceService workspaces, string slug, Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary viewData)
    {
        var workspace = await workspaces.GetBySlugAsync(slug);
        if (workspace is null) return null;

        viewData["BrandColor"] = workspace.EffectiveBrandColor;
        viewData["Title"] = $"{workspace.Name} — Testimonials";
        viewData["Description"] = workspace.Description ?? $"What people say about {workspace.Name}.";

        return new PublicWallViewModel
        {
            Name = workspace.Name,
            Slug = workspace.Slug,
            Description = workspace.Description,
            LogoPath = workspace.LogoPath,
            BrandColor = workspace.EffectiveBrandColor,
            Testimonials = await workspaces.GetPublicTestimonialsAsync(workspace.Id)
        };
    }
}
