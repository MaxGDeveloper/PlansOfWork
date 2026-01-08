namespace PlansOfWorkWebSite.Utils;

public static class WorkingHoursCalculator
{
    /// <summary>
    /// Рассчитывает количество рабочих часов в текущем месяце и году.
    /// </summary>
    /// <param name="hoursPerDay">Количество часов в рабочем дне (по умолчанию 8).</param>
    /// <param name="workDays">Массив рабочих дней недели (по умолчанию понедельник-пятница).</param>
    /// <returns>Количество рабочих часов.</returns>
    public static int CalculateWorkingHours(int hoursPerDay = 8,
                                           DayOfWeek[]? workDays = null)
    {
        // Используем текущую дату
        DateTime today = DateTime.Today;
        return CalculateWorkingHours(today.Year, today.Month, hoursPerDay, workDays);
    }

    /// <summary>
    /// Рассчитывает количество рабочих часов в указанном месяце
    /// </summary>
    /// <param name="year">Год</param>
    /// <param name="month">Месяц (1-12)</param>
    /// <param name="hoursPerDay">Количество часов в рабочем дне (по умолчанию 8)</param>
    /// <param name="workDays">Массив рабочих дней недели (по умолчанию понедельник-пятница)</param>
    /// <returns>Количество рабочих часов</returns>
    public static int CalculateWorkingHours(int year, int month,
                                           int hoursPerDay = 8,
                                           DayOfWeek[]? workDays = null)
    {
        if (workDays == null || workDays.Length == 0)
        {
            // По умолчанию: понедельник-пятница
            workDays =
            [
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday
            ];
        }

        DateTime firstDayOfMonth = new(year, month, 1);
        DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

        int workingHours = 0;

        for (DateTime date = firstDayOfMonth; date <= lastDayOfMonth; date = date.AddDays(1))
        {
            if (workDays.Contains(date.DayOfWeek))
            {
                workingHours += hoursPerDay;
            }
        }

        return workingHours;
    }
}
