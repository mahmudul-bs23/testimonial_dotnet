using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestimonialApp.Services;

namespace TestimonialApp.Controllers;

/// <summary>
/// Public, frameable wall for external sites: /embed/wall/{slug}.
/// Program.cs sends "frame-ancestors *" (and no X-Frame-Options) for /embed paths.
/// </summary>
[AllowAnonymous]
public class EmbedController(WorkspaceService workspaces) : Controller
{
    [HttpGet("embed/wall/{slug}")]
    public async Task<IActionResult> Wall(string slug)
    {
        var model = await WallController.LoadWallAsync(workspaces, slug, ViewData);
        if (model is null) return NotFound();
        return View(model);
    }
}
