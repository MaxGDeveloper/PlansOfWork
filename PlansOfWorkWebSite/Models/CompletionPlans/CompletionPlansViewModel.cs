using PlansOfWorkWebSite.Models.DTOs;
using PlansOfWorkWebSite.Utils;

namespace PlansOfWorkWebSite.Models.CompletionPlans;

public class CompletionPlansViewModel
{
    public int SelectedYear { get; set; }

    public int SelectedMonth { get; set; }

    public int DaysInMonth => DateTime.DaysInMonth(SelectedYear, SelectedMonth);

    public int HoursInMonth => WorkingHoursCalculator.CalculateWorkingHours(SelectedYear, SelectedMonth);

    public int WorkerId { get; set; }

    public string? ErrorText { get; set; }

    public List<WorkerTaskDto> TaskList { get; set; } = new();

    public List<MarkOfPlanDto> CurrentMarksOfPlan { get; set; } = new();

    public List<MarkOfPlanDto> GetPlansForDay(DateOnly date)
    {
        return CurrentMarksOfPlan
            .Where(x => x.WorkDate == date)
            .ToList();
    }
}
