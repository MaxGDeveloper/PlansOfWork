namespace PlansOfWorkWebSite.Models;

public class AuthenticationViewModel
{
    public LoginModel Login { get; set; } = new();

    public RegisterModel Register { get; set; } = new();

    public string? LoginError { get; set; }

    public string? RegisterError { get; set; }
}
