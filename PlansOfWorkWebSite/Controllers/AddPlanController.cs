using Microsoft.AspNetCore.Mvc;
using PlansOfWorkWebSite.Models.AddPlan;
using PlansOfWorkWebSite.Models.DTOs;

namespace PlansOfWorkWebSite.Controllers;

public class AddPlanController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AddPlanController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // GET: AddPlanController
    [HttpGet]
    public async Task<ActionResult> CreateForWorker(int id)
    {
        WorkerDto? worker = await GetWorkerInfoAsync(id);

        AddPlanViewModel model = new()
        {
            PlanModel = new()
            {
                WorkerFio = worker?.FioWorker
            }
        };

        return View("CreatePlan", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> CreatePlan()
    {
        return RedirectToAction("Index", "Home");
    }

    private async Task<WorkerDto?> GetWorkerInfoAsync(int id)
    {
        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage response = await client.GetAsync($"workerinfoid?workerId={id}");

        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<WorkerDto>();
    }
}
