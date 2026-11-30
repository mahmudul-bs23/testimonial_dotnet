namespace TestimonialApp.ViewModels;

public class DashboardViewModel
{
    public string WorkspaceName { get; set; } = "";
    public string Slug { get; set; } = "";
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Published { get; set; }
    public int Rejected { get; set; }
    public string CollectUrl { get; set; } = "";
    public string WallUrl { get; set; } = "";
    public List<TestimonialListItemViewModel> Recent { get; set; } = [];
}

public class CollectLinkViewModel
{
    public string WorkspaceName { get; set; } = "";
    public string CollectUrl { get; set; } = "";
}
