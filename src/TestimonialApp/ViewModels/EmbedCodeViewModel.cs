namespace TestimonialApp.ViewModels;

/// <summary>Data for the dashboard embed page (all derived server-side from the current workspace).</summary>
public class EmbedCodeViewModel
{
    public string EmbedUrl { get; set; } = "";
    public string WallUrl { get; set; } = "";
    public string Snippet { get; set; } = "";
}
