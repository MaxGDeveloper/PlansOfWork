using Microsoft.AspNetCore.Mvc;
using PlansOfWorkWebSite.Models;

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
        return View(new AuthPageViewModel());
    }
}
