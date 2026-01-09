namespace PlansOfWorkWebSite.Models.Home;

public class WorkerTaskProgressViewModel
{
    public string TaskTitle { get; set; } = string.Empty;

    public double CompletionRate { get; set; }

    public double PlannedHours { get; set; }

    public double FilledHours { get; set; }

    public int DisplayPercent { get; set; }

    public int WidthPercent { get; set; }

    public bool IsOverrun { get; set; }

    public string ProgressBarClass =>
        IsOverrun ? "bg-danger" : "bg-success";
}
