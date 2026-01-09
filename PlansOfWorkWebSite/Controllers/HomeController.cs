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
            HomeViewModel resultViewModel = await BuildHomeViewModelAsync();

            return Ok(resultViewModel);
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

    private async Task<HomeViewModel> BuildHomeViewModelAsync()
    {
        var viewModel = new HomeViewModel();

        var client = _httpClientFactory.CreateClient("Api");

        try
        {
            var workerIdClaim = User?.FindFirst("UserId");
            if (workerIdClaim == null || !int.TryParse(workerIdClaim.Value, out int workerId))
            {
                viewModel.ErrorText = "Ошибка получения ID пользователя. Пожалуйста, авторизуйтесь снова.";
                return viewModel; // возвращаем VM с заполнённой ошибкой
            }

            var authResponse = await client.GetAsync($"activetasks?workerId={workerId}");

            if (!authResponse.IsSuccessStatusCode)
            {
                // Можно прочитать тело ошибки для отладки/вывода
                var body = await authResponse.Content.ReadAsStringAsync();
                viewModel.ErrorText = $"Ошибка API: {(int)authResponse.StatusCode} {authResponse.ReasonPhrase} {body}";
                return viewModel;
            }

            viewModel.WorkerActiveTaskList = await authResponse.Content.ReadFromJsonAsync<List<WorkerTaskDto>>();

            viewModel.CountHoursInCurrentMonth = WorkingHoursCalculator.CalculateWorkingHours();
        }
        catch (Exception ex)
        {
            viewModel.ErrorText = "Ошибка при обращении к API: " + ex.Message;
   
            return viewModel;
        }

        return viewModel;
    }
}
