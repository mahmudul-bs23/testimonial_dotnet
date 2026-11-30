using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestimonialApp.Data;
using TestimonialApp.Models;
using TestimonialApp.Services;
using TestimonialApp.ViewModels;

namespace TestimonialApp.Controllers;

[Route("dashboard/settings")]
public class SettingsController(ApplicationDbContext db, WorkspaceService workspaces, LogoStorage logos)
    : DashboardControllerBase(workspaces)
{
    protected override bool AllowNoWorkspace => true;

    [HttpGet("")]
    public IActionResult Index()
    {
        ViewData["Nav"] = "settings";
        var ws = CurrentWorkspace;
        var model = ws is null
            ? new SettingsViewModel { IsNew = true }
            : new SettingsViewModel
            {
                Name = ws.Name,
                Slug = ws.Slug,
                Description = ws.Description,
                BrandColor = ws.BrandColor,
                CurrentLogoPath = ws.LogoPath
            };
        return View(model);
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SettingsViewModel model)
    {
        ViewData["Nav"] = "settings";
        var ws = CurrentWorkspace; // null on first-time setup
        model.IsNew = ws is null;
        model.CurrentLogoPath = ws?.LogoPath;
        model.Slug ??= ""; // format already validated by the [RegularExpression] attribute

        if (SettingsViewModel.ReservedSlugs.Contains(model.Slug))
            ModelState.AddModelError(nameof(model.Slug), "This slug is reserved, please choose another.");
        else if (await db.Workspaces.AnyAsync(w => w.Slug == model.Slug && (ws == null || w.Id != ws.Id)))
            ModelState.AddModelError(nameof(model.Slug), "This slug is already taken.");

        if (model.Logo is not null && LogoStorage.Validate(model.Logo) is { } logoError)
            ModelState.AddModelError(nameof(model.Logo), logoError);

        if (!ModelState.IsValid) return View(model);

        var now = DateTime.UtcNow;
        if (ws is null)
        {
            ws = new Workspace
            {
                OwnerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                CreatedAt = now
            };
            db.Workspaces.Add(ws);
        }

        ws.Name = model.Name.Trim();
        ws.Slug = model.Slug;
        ws.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        ws.BrandColor = string.IsNullOrWhiteSpace(model.BrandColor) ? null : model.BrandColor.ToLowerInvariant();
        ws.UpdatedAt = now;

        if (model.Logo is not null)
        {
            logos.Delete(ws.LogoPath);
            ws.LogoPath = await logos.SaveAsync(model.Logo);
        }
        else if (model.RemoveLogo)
        {
            logos.Delete(ws.LogoPath);
            ws.LogoPath = null;
        }

        await db.SaveChangesAsync();

        if (model.IsNew)
        {
            TempData["Success"] = "Your testimonial page is ready! Share your collection link to start receiving testimonials.";
            return Redirect("/dashboard");
        }
        TempData["Success"] = "Settings saved.";
        return RedirectToAction(nameof(Index));
    }
}
