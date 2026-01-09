using PlansOfWorkWebSite.Models.DTOs;
using System.Security.Claims;

namespace PlansOfWorkWebSite.Models.Home;

public class HomeViewModel
{
    public List<WorkerDto>? WorkerList { get; set; }

    public List<WorkerTaskDto>? WorkerActiveTaskList { get; set; }

    public List<WorkerTaskProgressViewModel> Tasks { get; set; } = new();

    public int CountHoursInCurrentMonth { get; set; } = 0;

    public string? ErrorText { get; set; } = string.Empty;

    public int workerId { get; set; } = 0;
}
