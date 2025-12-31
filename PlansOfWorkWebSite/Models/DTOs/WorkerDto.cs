namespace PlansOfWorkWebSite.Models.DTOs;

public class WorkerDto
{
    public int RnWorker { get; set; }

    public required string LoginWorker { get; set; }

    public required string Email { get; set; }

    public required string RoleWorker { get; set; }

    public required string FioWorker { get; set; }
}
