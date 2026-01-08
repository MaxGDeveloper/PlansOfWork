using PlansOfWorkWebSite.Models.DTOs;

namespace PlansOfWorkWebSite.Models.Home;

public class HomeViewModel
{
    public List<WorkerDto>? WorkerList { get; set; }

    public List<WorkerTaskDto>? WorkerActiveTaskList { get; set; }

    public string? ErrorText { get; set; } = string.Empty;
}
