namespace PlansOfWorkWebSite.Models;

public class HomeViewModel
{
    public List<WorkerDto>? WorkerList { get; set; }

    public string? ErrorText { get; set; } = string.Empty;
}
