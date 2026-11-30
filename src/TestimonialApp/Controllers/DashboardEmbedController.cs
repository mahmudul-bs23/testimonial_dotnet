using Microsoft.AspNetCore.Mvc;
using TestimonialApp.Services;
using TestimonialApp.ViewModels;

namespace TestimonialApp.Controllers;

/// <summary>Dashboard page with the copyable iframe snippet for the current user's wall.</summary>
[Route("dashboard/embed")]
public class DashboardEmbedController(WorkspaceService workspaces) : DashboardControllerBase(workspaces)
{
    [HttpGet("")]
    public IActionResult Index()
    {
        ViewData["Nav"] = "embed";
        ViewData["Title"] = "Embed";

        var embedUrl = AbsoluteUrl($"/embed/wall/{Uri.EscapeDataString(CurrentWorkspace.Slug)}");
        return View(new EmbedCodeViewModel
        {
            EmbedUrl = embedUrl,
            WallUrl = AbsoluteUrl($"/wall/{Uri.EscapeDataString(CurrentWorkspace.Slug)}"),
            Snippet = $"""
                <iframe
                  src="{embedUrl}"
                  width="100%"
                  height="500"
                  frameborder="0"
                  loading="lazy"
                  title="Testimonials">
                </iframe>
                """
        });
    }
}
