namespace PlansOfWorkWebSite.Models.AddPlan;

public class AddPlanViewModel
{
    public AddPlanModel PlanModel { get; set; } = new();

    public string? PlanError { get; set; }

}
