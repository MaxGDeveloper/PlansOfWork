using PlansOfWorkWebSite.Models.DTOs;

namespace PlansOfWorkWebSite.Models.CompletionPlans;

public class CompletionPlansViewModel
{
    public int SelectedYear { get; set; }

    public int SelectedMonth { get; set; }

    public int DaysInMonth => DateTime.DaysInMonth(SelectedYear, SelectedMonth);

    public List<WorkerTaskDto> ActiveTaskList { get; set; } = new();

    public List<MarkOfPlanDto> CurrentMarksOfPlan { get; set; } = new();

    public int WorkerId { get; set; }

    public string? ErrorText { get; set; }

    public List<MarkOfPlanDto> GetPlansForDay(DateOnly date)
    {
        return CurrentMarksOfPlan
            .Where(x => x.WorkDate == date)
            .ToList();
    }
}
