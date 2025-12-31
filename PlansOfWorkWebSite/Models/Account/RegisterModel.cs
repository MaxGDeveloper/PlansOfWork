using System.ComponentModel.DataAnnotations;

namespace PlansOfWorkWebSite.Models.Account;

public class RegisterModel
{
    [Required(ErrorMessage = "Придумайте логин для входа")]
    [StringLength(20, MinimumLength = 3, ErrorMessage = "Логин должен быть от 3 до 20 символов")]
    [Display(Name = "Логин")]
    public string? RegisterLogin { get; set; } = string.Empty;

    [Required(ErrorMessage = "Придумайте пароль")]
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен быть не менее 6 символов")]
    [Display(Name = "Пароль")]
    public string? RegisterPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите email для восстановления пароля")]
    [EmailAddress(ErrorMessage = "Введите корректный email адрес")]
    [Display(Name = "Email")]
    public string? Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите ваше полное имя")]
    [Display(Name = "ФИО")]
    public string? FullName { get; set; } = string.Empty;

    [Display(Name = "Запомнить меня")]
    public bool RegisterRememberMe { get; set; }
}
