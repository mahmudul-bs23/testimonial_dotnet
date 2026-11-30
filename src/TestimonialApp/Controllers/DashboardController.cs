using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestimonialApp.Data;
using TestimonialApp.Models;
using TestimonialApp.Services;
using TestimonialApp.ViewModels;

namespace TestimonialApp.Controllers;

[Route("dashboard")]
public class DashboardController(ApplicationDbContext db, WorkspaceService workspaces)
    : DashboardControllerBase(workspaces)
{
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewData["Nav"] = "dashboard";
        var ws = CurrentWorkspace;
        var mine = db.Testimonials.AsNoTracking().Where(t => t.WorkspaceId == ws.Id);

        var counts = await mine.GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count);

        var model = new DashboardViewModel
        {
            WorkspaceName = ws.Name,
            Slug = ws.Slug,
            Pending = counts.GetValueOrDefault(TestimonialStatus.Pending),
            Published = counts.GetValueOrDefault(TestimonialStatus.Published),
            Rejected = counts.GetValueOrDefault(TestimonialStatus.Rejected),
            CollectUrl = AbsoluteUrl($"/collect/{ws.Slug}"),
            WallUrl = AbsoluteUrl($"/wall/{ws.Slug}"),
            Recent = await mine.OrderByDescending(t => t.CreatedAt).Take(5)
                .Select(TestimonialsController.ToListItem).ToListAsync()
        };
        model.Total = model.Pending + model.Published + model.Rejected;
        return View(model);
    }

    [HttpGet("collect")]
    public IActionResult Collect()
    {
        ViewData["Nav"] = "collect";
        return View(new CollectLinkViewModel
        {
            WorkspaceName = CurrentWorkspace.Name,
            CollectUrl = AbsoluteUrl($"/collect/{CurrentWorkspace.Slug}")
        });
    }

    /// <summary>Sidebar "Wall" link: opens the owner's public wall.</summary>
    [HttpGet("wall")]
    public IActionResult Wall() => Redirect($"/wall/{CurrentWorkspace.Slug}");
}
