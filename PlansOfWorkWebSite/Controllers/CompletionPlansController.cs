using Microsoft.AspNetCore.Mvc;
using PlansOfWorkWebSite.Models.CompletionPlans;
using PlansOfWorkWebSite.Models.DTOs;

namespace PlansOfWorkWebSite.Controllers;

public class CompletionPlansController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public CompletionPlansController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<ActionResult> FillPlans(int id, int? year, int? month)
    {
        CompletionPlansViewModel viewModel = new()
        {
            SelectedYear = year ?? DateTime.Now.Year,
            SelectedMonth = month ?? DateTime.Now.Month,
        };

        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage authResponse;

        try
        {
            // Получение списка активных задач
            authResponse = await client.GetAsync($"activetasks?workerId={id}");

            viewModel.ActiveTaskList = await authResponse.Content.ReadFromJsonAsync<List<WorkerTaskDto>>() ?? [];

            // Получение списка всех описаний выполнения работ за стандартный период
            authResponse = await client.GetAsync($"allmarksofplan?year={viewModel.SelectedYear}&month={viewModel.SelectedMonth}&workerId={id}");

            viewModel.CurrentMarksOfPlan = await authResponse.Content.ReadFromJsonAsync<List<MarkOfPlanDto>>() ?? [];

            viewModel.WorkerId = id;
        }
        catch (Exception ex)
        {
            viewModel.ErrorText = "Ошибка при обращении к API: " + ex.Message;
            return View("CompletionPlans", viewModel);
        }

        return View("CompletionPlans", viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> GetMonthData(int year, int month, int workerId)
    {
        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage authResponse;

        authResponse = await client.GetAsync($"allmarksofplan?year={year}&month={month}&workerId={workerId}");

        List<MarkOfPlanDto> allMarksOfPlan = await authResponse.Content.ReadFromJsonAsync<List<MarkOfPlanDto>>() ?? [];

        return Json(allMarksOfPlan);
    }
}
