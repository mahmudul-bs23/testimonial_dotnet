using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TestimonialApp.Models;
using TestimonialApp.Services;

namespace TestimonialApp.Controllers;

/// <summary>
/// Base for all /dashboard controllers: requires login and loads the current user's workspace
/// (from the auth cookie, never from client input). Users without a workspace are sent to settings
/// to create one.
/// </summary>
[Authorize]
public abstract class DashboardControllerBase(WorkspaceService workspaces) : Controller
{
    protected WorkspaceService Workspaces { get; } = workspaces;

    /// <summary>The signed-in user's workspace. Always set inside actions (unless AllowNoWorkspace).</summary>
    protected Workspace CurrentWorkspace { get; private set; } = null!;

    /// <summary>Set to true on controllers that must work before a workspace exists (settings).</summary>
    protected virtual bool AllowNoWorkspace => false;

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var workspace = await Workspaces.GetForUserAsync(User);
        if (workspace is null && !AllowNoWorkspace)
        {
            TempData["Success"] = "Welcome! Start by creating your testimonial page.";
            context.Result = RedirectToAction("Index", "Settings");
            return;
        }
        CurrentWorkspace = workspace!;
        ViewData["WorkspaceSlug"] = workspace?.Slug;
        await next();
    }

    protected string AbsoluteUrl(string path) => $"{Request.Scheme}://{Request.Host}{path}";
}
