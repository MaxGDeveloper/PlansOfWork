using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PlansOfWorkWebSite.Models;
using System.Security.Claims;

namespace PlansOfWorkWebSite.Controllers;

public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View("Index", new HomeIndexViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model)
    {
        var viewModel = new HomeIndexViewModel
        {
            Login = model
        };

        if (!ModelState.IsValid)
        {
            viewModel.LoginError = "Проверьте введённые данные";
            return View("Index", viewModel);
        }

        var client = _httpClientFactory.CreateClient("Api");
        HttpResponseMessage authResponse = await client.PostAsync(
            $"authorization?login={model.LoginUsername}&password={model.LoginPassword}",
            null);

        string responseContent = await authResponse.Content.ReadAsStringAsync();
        if (!authResponse.IsSuccessStatusCode || responseContent != "Успешная авторизация.")
        {
            viewModel.LoginError = "Неверный логин или пароль";
            return View("Index", viewModel);
        }

        WorkerDto? worker = await GetWorkerInfoAsync(model.LoginUsername!);
        if (worker == null)
        {
            viewModel.LoginError = "Не удалось получить данные пользователя";
            return View("Index", viewModel);
        }

        // 🔐 Claims
        List<Claim> claims = new()
        {
            new(ClaimTypes.NameIdentifier, worker.LoginWorker),
            new(ClaimTypes.Name, worker.FioWorker),
            new(ClaimTypes.Email, worker.Email)
        };

        if (!string.IsNullOrEmpty(worker.RoleWorker))
            claims.Add(new(ClaimTypes.Role, worker.RoleWorker));

        ClaimsIdentity identity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = model.RememberMe });

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task<WorkerDto?> GetWorkerInfoAsync(string login)
    {
        var client = _httpClientFactory.CreateClient("Api");

        var response = await client.GetAsync($"workerinfo?login={Uri.EscapeDataString(login)}");

        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<WorkerDto>();
    }
}
