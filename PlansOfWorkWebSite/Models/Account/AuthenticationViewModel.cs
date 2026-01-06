namespace PlansOfWorkWebSite.Models.Account;

public class AuthenticationViewModel
{
    public LoginModel Login { get; set; } = new();

    public RegisterModel Register { get; set; } = new();

    public string? LoginError { get; set; }

    public string? RegisterError { get; set; }

    public AuthTab ActiveTab { get; set; } = AuthTab.Login;
}

public enum AuthTab
{
    Login,
    Register
}
