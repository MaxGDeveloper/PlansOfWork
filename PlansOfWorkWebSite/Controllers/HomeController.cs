using Microsoft.AspNetCore.Mvc;
using PlansOfWorkWebSite.Models;
using PlansOfWorkWebSite.Models.DTOs;
using PlansOfWorkWebSite.Models.Home;
using PlansOfWorkWebSite.Utils;
using System.Diagnostics;
using System.Security.Claims;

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
        HomeViewModel viewModel = new();

        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage authResponse;

        if (User.Identity?.IsAuthenticated == true && User.IsInRole("manager"))
        {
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
        else if (User.Identity?.IsAuthenticated == true && User.IsInRole("worker"))
        {
            try
            {
                Claim? workerIdClaim = User?.FindFirst("UserId");

                if (workerIdClaim == null || !int.TryParse(workerIdClaim.Value, out int workerId))
                {
                    viewModel.ErrorText = "Ошибка получения ID пользователя. Пожалуйста авторизуйтесь снова.";
                    return View("Index", viewModel);
                }

                authResponse = await client.GetAsync($"activetasks?workerId={workerId}");

                viewModel.WorkerActiveTaskList = await authResponse.Content.ReadFromJsonAsync<List<WorkerTaskDto>>();

                viewModel.CountHoursInCurrentMonth = WorkingHoursCalculator.CalculateWorkingHours();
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
