using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestimonialApp.Data;
using TestimonialApp.Models;
using TestimonialApp.Services;
using TestimonialApp.ViewModels;

namespace TestimonialApp.Controllers;

/// <summary>
/// Moderation of the current user's testimonials. Every lookup is scoped to the
/// current workspace, so ids belonging to other users simply return 404.
/// </summary>
[Route("dashboard/testimonials")]
public class TestimonialsController(ApplicationDbContext db, WorkspaceService workspaces)
    : DashboardControllerBase(workspaces)
{
    private const int PageSize = 15;

    internal static readonly Expression<Func<Testimonial, TestimonialListItemViewModel>> ToListItem = t =>
        new TestimonialListItemViewModel
        {
            Id = t.Id,
            SubmitterName = t.SubmitterName,
            Text = t.Text,
            Rating = t.Rating,
            ConsentToDisplay = t.ConsentToDisplay,
            Status = t.Status,
            CreatedAt = t.CreatedAt
        };

    private IQueryable<Testimonial> Mine => db.Testimonials.Where(t => t.WorkspaceId == CurrentWorkspace.Id);

    [HttpGet("")]
    public async Task<IActionResult> Index(TestimonialStatus? status, string? q, int page = 1)
    {
        ViewData["Nav"] = "testimonials";

        var counts = await Mine.GroupBy(t => t.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key.ToString(), x => x.Count);
        counts["All"] = counts.Values.Sum();

        var query = Mine.AsNoTracking();
        if (status.HasValue) query = query.Where(t => t.Status == status);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(t => t.SubmitterName.Contains(term) || t.Text.Contains(term)
                                     || (t.SubmitterCompany != null && t.SubmitterCompany.Contains(term)));
        }

        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        return View(new TestimonialListViewModel
        {
            Filter = status,
            Search = q,
            Counts = counts,
            Page = page,
            TotalPages = totalPages,
            Items = await query.OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * PageSize).Take(PageSize)
                .Select(ToListItem).ToListAsync()
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        ViewData["Nav"] = "testimonials";
        var t = await Mine.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();
        return View(ToEditModel(t));
    }

    [HttpPost("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Details(int id,
        [Bind("Text,SubmitterName,SubmitterRole,SubmitterCompany,Rating")] TestimonialEditViewModel model)
    {
        ViewData["Nav"] = "testimonials";
        var t = await Mine.FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();

        if (!ModelState.IsValid)
        {
            // Refill display-only fields from the database, keep the user's edits.
            var display = ToEditModel(t);
            display.Text = model.Text;
            display.SubmitterName = model.SubmitterName;
            display.SubmitterRole = model.SubmitterRole;
            display.SubmitterCompany = model.SubmitterCompany;
            display.Rating = model.Rating;
            return View(display);
        }

        t.Text = model.Text.Trim();
        t.SubmitterName = model.SubmitterName.Trim();
        t.SubmitterRole = string.IsNullOrWhiteSpace(model.SubmitterRole) ? null : model.SubmitterRole.Trim();
        t.SubmitterCompany = string.IsNullOrWhiteSpace(model.SubmitterCompany) ? null : model.SubmitterCompany.Trim();
        t.Rating = model.Rating;
        t.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        TempData["Success"] = "Testimonial updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost("{id:int}/approve")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? returnUrl)
    {
        var t = await Mine.FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();

        if (t.TryPublish(DateTime.UtcNow))
        {
            await db.SaveChangesAsync();
            TempData["Success"] = $"Testimonial from {t.SubmitterName} is now published.";
        }
        else
        {
            TempData["Error"] = $"Can't publish: {t.SubmitterName} did not give consent to display this testimonial publicly.";
        }
        return BackTo(returnUrl, id);
    }

    [HttpPost("{id:int}/reject")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? returnUrl)
    {
        var t = await Mine.FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();

        t.Reject(DateTime.UtcNow);
        await db.SaveChangesAsync();
        TempData["Success"] = $"Testimonial from {t.SubmitterName} was rejected.";
        return BackTo(returnUrl, id);
    }

    [HttpPost("{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await Mine.FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();

        db.Testimonials.Remove(t);
        await db.SaveChangesAsync();
        TempData["Success"] = "Testimonial deleted.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult BackTo(string? returnUrl, int id) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Details), new { id });

    private static TestimonialEditViewModel ToEditModel(Testimonial t) => new()
    {
        Id = t.Id,
        Text = t.Text,
        SubmitterName = t.SubmitterName,
        SubmitterRole = t.SubmitterRole,
        SubmitterCompany = t.SubmitterCompany,
        Rating = t.Rating,
        SubmitterEmail = t.SubmitterEmail,
        ConsentToDisplay = t.ConsentToDisplay,
        Status = t.Status,
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt,
        PublishedAt = t.PublishedAt
    };
}
