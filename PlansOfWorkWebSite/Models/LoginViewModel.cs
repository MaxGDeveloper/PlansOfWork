using System.ComponentModel.DataAnnotations;

namespace PlansOfWorkWebSite.Models;

public class LoginViewModel
{
    [Required]
    [Display(Name = "Логин")]
    public string Login { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; }

    [Display(Name = "Запомнить меня")]
    public bool RememberMe { get; set; }
}
