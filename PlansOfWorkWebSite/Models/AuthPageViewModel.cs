namespace PlansOfWorkWebSite.Models;

public class AuthPageViewModel
{
    public LoginViewModel Authorization { get; set; } = new();

    public RegisterViewModel Register { get; set; } = new();
}
