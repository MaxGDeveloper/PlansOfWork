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
            authResponse = await client.GetAsync($"historytasks?workerId={id}&year={viewModel.SelectedYear}&month={viewModel.SelectedMonth}");

            viewModel.TaskList = await authResponse.Content.ReadFromJsonAsync<List<WorkerTaskDto>>() ?? [];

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

    [HttpPost]
    public async Task<IActionResult> AddPlan(int workerId, int selectedYear, int selectedMonth, int taskId, DateOnly dateOfAddMark, double hoursSpent, string description)
    {
        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage response;

        try
        {
            // Формируем URL для API
            var apiUrl = $"createmarkforplan?" +
                        $"workerId={workerId}" +
                        $"&taskId={taskId}" +
                        $"&dateOfAddMark={dateOfAddMark:yyyy-MM-dd}" +
                        $"&hoursSpent={hoursSpent}" +
                        $"&description={Uri.EscapeDataString(description)}";

            // Отправляем запрос к API
            response = await client.PostAsync(apiUrl, null);

            if (response.IsSuccessStatusCode)
            {
                // Успешно - обновляем страницу
                return RedirectToAction("FillPlans", new { id = workerId, year = selectedYear, month = selectedMonth });
            }
            else
            {
                return View("CompletionPlans", new CompletionPlansViewModel() { ErrorText = "Ошибка при обращении к апи" });
            }
        }
        catch (Exception ex)
        {
            return View("CompletionPlans", new CompletionPlansViewModel() { ErrorText = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> UpdatePlan(int taskId, int planId, int workerId, int selectedYear, int selectedMonth, DateOnly dateOfAddMark, double hoursSpent, string description)
    {
        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage response;

        try
        {
            // Отправляем запрос к API
            response = await client.PutAsync($"updatemarkforpllan?rnDaily={planId}&rnTask={taskId}&hoursSpent={hoursSpent}&description={description}", null);

            string responseContent = await response.Content.ReadAsStringAsync();

            if (responseContent == "Запись успешно обновлена")
            {
                // Успешно - обновляем страницу
                return RedirectToAction("FillPlans", new { id = workerId, year = selectedYear, month = selectedMonth });
            }
            else
            {
                return View("CompletionPlans", new CompletionPlansViewModel()
                {
                    ErrorText = "Ошибка при обращении к апи",
                    WorkerId = workerId,
                    SelectedYear = selectedYear,
                    SelectedMonth = selectedMonth
                });
            }
        }
        catch (Exception ex)
        {
            return View("CompletionPlans", new CompletionPlansViewModel()
            {
                ErrorText = ex.Message,
                WorkerId = workerId,
                SelectedYear = selectedYear,
                SelectedMonth = selectedMonth
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeletePlan(int workId, int selectedYear, int selectedMonth, int workerId)
    {
        HttpClient client = _httpClientFactory.CreateClient("Api");

        HttpResponseMessage response;

        try
        {
            // Отправляем запрос к API
            response = await client.DeleteAsync($"deletemarkforplan?rnDaily={workId}");

            string responseContent = await response.Content.ReadAsStringAsync();

            if (responseContent == "Запись успешно удалена")
            {
                // Успешно - обновляем страницу
                return RedirectToAction("FillPlans", new { id = workerId, year = selectedYear, month = selectedMonth });
            }
            else
            {
                return View("CompletionPlans", new CompletionPlansViewModel() 
                { 
                    ErrorText = "Ошибка при обращении к апи", 
                    WorkerId = workerId, 
                    SelectedYear = selectedYear, 
                    SelectedMonth = selectedMonth 
                });
            }
        }
        catch (Exception ex)
        {
            return View("CompletionPlans", new CompletionPlansViewModel() 
            {
                ErrorText = ex.Message,
                WorkerId = workerId,
                SelectedYear = selectedYear,
                SelectedMonth = selectedMonth
            });
        }
    }
}
