using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PlansOfWorkWebSite.Models;
using PlansOfWorkWebSite.Models.DTOs;
using PlansOfWorkWebSite.Models.Home;

namespace PlansOfWorkWebSite.Controllers;

public class HomeController : Controller
{

    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true && User.IsInRole("manager"))
        {
            HomeViewModel viewModel = new();

            HttpClient client = _httpClientFactory.CreateClient("Api");

            HttpResponseMessage authResponse;

            try
            {
                authResponse = await client.GetAsync("homeworkers");

                viewModel.WorkerList = await authResponse.Content.ReadFromJsonAsync<List<WorkerDto>>();
            }
            catch (Exception ex)
            {
                viewModel.ErrorText = "Ошибка при обращении к API: " + ex.Message;
                return View("Index", viewModel);
            }

            return View(viewModel);
        }

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
