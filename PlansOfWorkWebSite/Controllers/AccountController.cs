using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PlansOfWorkWebSite.Models.Account;
using PlansOfWorkWebSite.Models.DTOs;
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
        return View("Index", new AuthenticationViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model)
    {
        AuthenticationViewModel viewModel = new()
        {
            Login = model
        };

        if (!ModelState.IsValid)
        {
            viewModel.LoginError = "Проверьте введённые данные";
            return View("Index", viewModel);
        }

        HttpClient client = _httpClientFactory.CreateClient("Api");

        // Кодируем параметры
        string url = "authorization?"
            + "login=" + Uri.EscapeDataString(model.LoginUsername ?? string.Empty)
            + "&password=" + Uri.EscapeDataString(model.LoginPassword ?? string.Empty);

        HttpResponseMessage authResponse;

        try
        {
            authResponse = await client.PostAsync(url, null);
        }
        catch (Exception ex)
        {
            viewModel.RegisterError = "Ошибка при обращении к API: " + ex.Message;
            return View("Index", viewModel);
        }

        string responseContent = await authResponse.Content.ReadAsStringAsync();

        if (!authResponse.IsSuccessStatusCode || responseContent != "Успешная авторизация.")
        {
            viewModel.LoginError = responseContent;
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
        {
            claims.Add(new(ClaimTypes.Role, worker.RoleWorker.Trim().ToLowerInvariant()));
        }

        ClaimsIdentity identity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = model.LoginRememberMe });

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        AuthenticationViewModel viewModel = new()
        {
            Register = model
        };

        if (!ModelState.IsValid)
        {
            viewModel.LoginError = "Проверьте введённые данные";
            return View("Index", viewModel);
        }

        HttpClient client = _httpClientFactory.CreateClient("Api");

        // Кодируем параметры
        string url = "register?"
            + "login=" + Uri.EscapeDataString(model.RegisterLogin ?? string.Empty)
            + "&fio=" + Uri.EscapeDataString(model.FullName ?? string.Empty)
            + "&emailAddress=" + Uri.EscapeDataString(model.Email ?? string.Empty)
            + "&password=" + Uri.EscapeDataString(model.RegisterPassword ?? string.Empty);

        HttpResponseMessage apiResponse;

        try
        {
            apiResponse = await client.PostAsync(url, null);
        }
        catch (Exception ex)
        {
            viewModel.RegisterError = "Ошибка при обращении к API: " + ex.Message;
            return View("Index", viewModel);
        }

        string responseContent = await apiResponse.Content.ReadAsStringAsync();

        if (!apiResponse.IsSuccessStatusCode || responseContent != "Успешная регистрация.")
        {
            viewModel.LoginError = responseContent;
            return View("Index", viewModel);
        }

        WorkerDto? worker = await GetWorkerInfoAsync(model.RegisterLogin!);

        if (worker != null)
        {
            List<Claim> claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, worker.LoginWorker),
                new(ClaimTypes.Name, worker.FioWorker),
                new(ClaimTypes.Email, worker.Email ?? string.Empty)
            };

            if (!string.IsNullOrEmpty(worker.RoleWorker))
            {
                claims.Add(new(ClaimTypes.Role, worker.RoleWorker.Trim().ToLowerInvariant()));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = model.RegisterRememberMe } // или model.RememberMe если есть флаг
            );

            return RedirectToAction("Index", "Home");
        }
        else
        {
            // Если по какой-то причине не удалось получить информацию о только что созданном пользователе,
            // возвращаемся на Index и предложим залогиниться.
            viewModel.Login.LoginUsername = model.RegisterLogin ?? string.Empty;
            return View("Index", viewModel);
        }
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task<WorkerDto?> GetWorkerInfoAsync(string login)
    {
        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage response = await client.GetAsync($"workerinfo?login={Uri.EscapeDataString(login)}");

        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<WorkerDto>();
    }
}
