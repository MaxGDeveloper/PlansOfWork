using Microsoft.AspNetCore.Mvc;
using PlansOfWorkWebSite.Models;
using PlansOfWorkWebSite.Models.Account;
using PlansOfWorkWebSite.Models.AddPlan;
using PlansOfWorkWebSite.Models.DTOs;
using System.Diagnostics;
using System.Security.Claims;

namespace PlansOfWorkWebSite.Controllers;

public class AddPlanController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AddPlanController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<ActionResult> CreateForWorker(int id)
    {
        WorkerDto? worker = await GetWorkerInfoAsync(id);

        if (worker == null)
        {
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        AddPlanViewModel model = new()
        {
            PlanModel = new()
            {
                WorkerId = id,
                WorkerFio = worker?.FioWorker
            }
        };

        return View("CreatePlan", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> CreatePlan(AddPlanModel model)
    {
        Claim? userIdClaim = ClaimsPrincipal.Current?.FindFirst("UserId");

        if (userIdClaim != null)
        {
            int managerId = int.Parse(userIdClaim.Value);

            string resultAddTask = await CreateTaskForWorker(model.WorkerId, managerId, model.Title!, model.Description, model.Month!);
        }
        else
        {
            AddPlanViewModel viewModel = new()
            {
                PlanModel = model,
                PlanError = "Ошибка при получении данных менеджера. Повторите авторизацию"
            };

            return View("CreatePlan", viewModel);
        }

        

        return RedirectToAction("Index", "Home");
    }

    private async Task<WorkerDto?> GetWorkerInfoAsync(int id)
    {
        try
        {
            HttpClient client = _httpClientFactory.CreateClient("Api");

            HttpResponseMessage response = await client.GetAsync($"workerinfoid?workerId={id}");

            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<WorkerDto>();
        }
        catch (Exception)
        {
            return null;
        }
    }

    private async Task<string> CreateTaskForWorker(int workerId, int managerId, string taskTitle, string? taskDescription, string executionMonth)
    {
        try
        {
            HttpClient client = _httpClientFactory.CreateClient("Api");

            string url = "createnewtask?"
            + "workerId=" + workerId
            + "&managerId=" + managerId
            + "&taskTitle=" + Uri.EscapeDataString(taskTitle)
            + "&taskDescription" + Uri.EscapeDataString(taskDescription)
            + "&executionMonth" + Uri.EscapeDataString(executionMonth);

            HttpResponseMessage response = await client.PostAsync(url, null);

            return await response.Content.ReadAsStringAsync();
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }
}
