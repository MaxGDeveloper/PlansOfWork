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

    // GET: AddPlanController/Details/5
    public async Task<ActionResult> Index(int id)
    {
        WorkerDto? worker = await GetWorkerInfoAsync(id);

        AddPlanViewModel model = new()
        {
            planModel = new() { WorkerFio = worker?.FioWorker }
        };

        return View(model);
    }

    private async Task<WorkerDto?> GetWorkerInfoAsync(int id)
    {
        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage response = await client.GetAsync($"workerinfoid?workerId={id}");

        if (!response.IsSuccessStatusCode) return null;

        return await response.Content.ReadFromJsonAsync<WorkerDto>();
    }
}
