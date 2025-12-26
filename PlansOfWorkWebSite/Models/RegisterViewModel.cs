using System.ComponentModel.DataAnnotations;

namespace PlansOfWorkWebSite.Models;

public class RegisterViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Логин")]
    public string Login { get; set; }

    [Required]
    [EmailAddress]
    [Display(Name = "Электронная почта")]
    public string Email { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "ФИО")]
    public string FullName { get; set; }
}
