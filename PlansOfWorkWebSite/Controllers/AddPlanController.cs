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

        if (TempData["CreatePlanErrorMessage"] != null)
        {
            model.PlanError = TempData["CreatePlanErrorMessage"]?.ToString();
        }

        return View("CreatePlan", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> CreatePlan(AddPlanModel model)
    {
        Claim? managerIdClaim = User?.FindFirst("UserId");

        if (managerIdClaim == null || !int.TryParse(managerIdClaim.Value, out int managerId))
        {
            // безопасное поведение: положим ошибку в TempData и перенаправим
            TempData["CreatePlanErrorMessage"] = "Не удалось определить менеджера. Пожалуйста, авторизуйтесь снова.";

            return RedirectToAction("Index", "Home");
        }

        try
        {
            string resultAddTask = await CreateTaskForWorker(model.WorkerId, managerId, model.Title!, model.Description, model.Month!);

            bool success = string.Equals(resultAddTask, "Пункт плана создан", StringComparison.OrdinalIgnoreCase);

            if (success)
            {
                TempData["CreatePlanSuccessMessage"] = "Пункт плана успешно создан.";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                // Если API вернул ошибку — положим текст ошибки в TempData и перенаправим или вернём на форму
                TempData["CreatePlanErrorMessage"] = !string.IsNullOrEmpty(resultAddTask)
                    ? $"Ошибка при создании плана: {resultAddTask}"
                    : "Не удалось создать пункт плана. Попробуйте ещё раз.";
                
                return RedirectToAction("CreateForWorker", new { id = model.WorkerId });
            }
        }
        catch (Exception error)
        {
            TempData["CreatePlanErrorMessage"] = $"Произошла непредвиденная ошибка при создании плана: {error.Message}";

            return RedirectToAction("Index", "Home");
        }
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
            + "&taskDescription=" + Uri.EscapeDataString(taskDescription ?? string.Empty)
            + "&executionMonth=" + Uri.EscapeDataString(executionMonth);

            HttpResponseMessage response = await client.PostAsync(url, null);

            return await response.Content.ReadAsStringAsync();
        }
        catch (Exception error)
        {
            return error.Message;
        }
    }
}
