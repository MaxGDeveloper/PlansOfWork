using System.ComponentModel.DataAnnotations;

namespace PlansOfWorkWebSite.Models.Account;

public class LoginModel
{
    [Required(ErrorMessage = "Поле обязательно к заполнению")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Логин от 3 до 20 символов")]
    [Display(Name = "Логин")]
    public string? LoginUsername { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле обязательно к заполнению")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль не менее 6 символов")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string? LoginPassword { get; set; } = string.Empty;

    [Display(Name = "Запомнить меня")]
    public bool LoginRememberMe { get; set; }
}
