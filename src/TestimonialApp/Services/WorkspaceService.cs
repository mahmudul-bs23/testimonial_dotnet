using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TestimonialApp.Data;
using TestimonialApp.Models;
using TestimonialApp.ViewModels;

namespace TestimonialApp.Services;

/// <summary>
/// Small helper shared by controllers: resolves the current user's workspace and
/// provides the single "what is publicly visible" query used by the wall and the embed.
/// </summary>
public class WorkspaceService(ApplicationDbContext db)
{
    public Task<Workspace?> GetForUserAsync(ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Task.FromResult<Workspace?>(null);
        return db.Workspaces.FirstOrDefaultAsync(w => w.OwnerUserId == userId);
    }

    public Task<Workspace?> GetBySlugAsync(string slug)
    {
        var normalized = (slug ?? "").Trim().ToLowerInvariant();
        return db.Workspaces.AsNoTracking().FirstOrDefaultAsync(w => w.Slug == normalized);
    }

    /// <summary>Only published testimonials with consent, without any private fields.</summary>
    public Task<List<PublicTestimonialViewModel>> GetPublicTestimonialsAsync(int workspaceId) =>
        db.Testimonials.AsNoTracking()
            .Where(t => t.WorkspaceId == workspaceId
                        && t.Status == TestimonialStatus.Published
                        && t.ConsentToDisplay)
            .OrderByDescending(t => t.PublishedAt)
            .Select(t => new PublicTestimonialViewModel
            {
                Text = t.Text,
                Name = t.SubmitterName,
                Role = t.SubmitterRole,
                Company = t.SubmitterCompany,
                Rating = t.Rating,
                Date = t.PublishedAt ?? t.CreatedAt
            })
            .ToListAsync();
}
