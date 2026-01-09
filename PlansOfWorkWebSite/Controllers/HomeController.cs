using Microsoft.AspNetCore.Mvc;
using PlansOfWorkWebSite.Models;
using PlansOfWorkWebSite.Models.DTOs;
using PlansOfWorkWebSite.Models.Home;
using PlansOfWorkWebSite.Utils;
using System.Diagnostics;
using System.Globalization;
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

                viewModel.CountHoursInCurrentMonth = WorkingHoursCalculator.CalculateWorkingHours();

                viewModel.WorkerActiveTaskList = await authResponse.Content.ReadFromJsonAsync<List<WorkerTaskDto>>();

                viewModel.workerId = workerId;
            }
            catch (Exception ex)
            {
                viewModel.ErrorText = "Ошибка при обращении к API: " + ex.Message;
                return View("Index", viewModel);
            }

            foreach (var task in viewModel.WorkerActiveTaskList!)
            {
                double rate = task.CompletionRate;

                double plannedHours = viewModel.CountHoursInCurrentMonth * rate;

                double filledHours = task.CountFilledHoursForTask;

                double rawPercent =
                    plannedHours > 0
                        ? (filledHours / plannedHours) * 100
                        : (filledHours > 0 ? 100 : 0);

                viewModel.Tasks.Add(new WorkerTaskProgressViewModel
                {
                    TaskTitle = task.TaskTitle ?? "(без названия)",
                    CompletionRate = rate,
                    PlannedHours = Math.Round(plannedHours, 2),
                    FilledHours = Math.Round(filledHours, 2),
                    DisplayPercent = (int)Math.Round(rawPercent),
                    WidthPercent = (int)Math.Round(Math.Min(rawPercent, 100)),
                    IsOverrun = filledHours > plannedHours && plannedHours > 0
                });
            }

            return View(viewModel);
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveCompletionRates(
    [FromBody] List<TaskCompletedModel> models)
    {
        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage authResponse;

        if (models == null || models.Count == 0)
            return BadRequest("Список пуст.");

        // Диапазон + сумма
        double sum = 0;

        foreach (var m in models)
        {
            if (m.CompletionRate <= 0 || m.CompletionRate > 1)
                return BadRequest("Коэффициенты должны быть в диапазоне (0..1].");

            sum += m.CompletionRate;
        }

        sum = Math.Round(sum, 2);

        if (sum != 1D)
            return BadRequest($"Сумма коэффициентов должна быть равна 1. Сейчас: {sum}");

        // --- сохранение ---
        int successUpdate = 0;

        foreach (TaskCompletedModel item in models)
        {
            try
            {
                string completionRateFormatted = item.CompletionRate.ToString(CultureInfo.InvariantCulture);

                authResponse = await client.PostAsync($"updatecompletionrate?taskId={item.RnTask}&completionRate={completionRateFormatted}", null);

                string responseContent = await authResponse.Content.ReadAsStringAsync();

                if (responseContent == "Коэффициент выполнения обновлен")
                {
                    successUpdate++;
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Ошибка:" + ex.Message);
            }
        }

        if (successUpdate == models.Count())
        {
            return Ok();
        }
        else
        {
            return BadRequest("Не все пункты плана были обновлены");
        }
    }



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
