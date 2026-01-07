namespace PlansOfWorkWebSite.Models.AddPlan;

using System.ComponentModel.DataAnnotations;

public class AddPlanModel
{
    public int WorkerId { get; set; }

    [Required(ErrorMessage = "ФИО сотрудника обязательно для заполнения")]
    [Display(Name = "ФИО сотрудника")]
    public string? WorkerFio { get; set; }

    [Required(ErrorMessage = "Заголовок задачи обязателен")]
    [MinLength(5, ErrorMessage = "Минимальная длина заголовка 5 символов")]
    [StringLength(200, ErrorMessage = "Заголовок не должен превышать 200 символов")]
    [Display(Name = "Заголовок задачи")]
    public string? Title { get; set; }

    [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
    [Display(Name = "Подробности задачи, требования...")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Месяц выполнения обязателен")]
    [Display(Name = "Месяц выполнения")]
    public string? Month { get; set; }

    [Display(Name = "Статус")]
    public string? Status { get; set; } = "Активная";
}
