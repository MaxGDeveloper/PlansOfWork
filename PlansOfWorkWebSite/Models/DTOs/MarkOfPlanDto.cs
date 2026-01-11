namespace PlansOfWorkWebSite.Models.DTOs;

public class MarkOfPlanDto
{
    public long RnDaily { get; set; }

    public required string LinkedTaskTitle { get; set; }

    public int LinkedRnTask { get; set; }

    public string? Description { get; set; }

    public double HoursSpent { get; set; }

    public DateOnly WorkDate { get; set; }
}

