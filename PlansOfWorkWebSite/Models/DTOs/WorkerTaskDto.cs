namespace PlansOfWorkWebSite.Models.DTOs;

public class WorkerTaskDto
{
    public int RnTask { get; set; }

    public required string TaskTitle { get; set; }

    public string? TaskDescription { get; set; }

    public DateOnly ExecuteMonth { get; set; }

    public EmployeeTaskStatus EmployeeTaskStatus { get; set; }

    public double CompletionRate { get; set; } = 0;

    public DateTime CreateDate { get; set; }

    public double CountFilledHoursForTask { get; set; }
}

public enum EmployeeTaskStatus
{
    Active = 0,
    Completed = 1,
    Moved = 2
}
