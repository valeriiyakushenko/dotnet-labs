using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Scenarios;

// Щоб кирилиця коректно вводилась і виводилась у консолі
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

using var context = new AppDbContext();

// Кожен крок ЛР3 винесено в окремий клас у папці Scenarios,
// а тут лише меню, щоб усі CRUD-операції лишались доступними
while (true)
{
    Console.WriteLine("\n===== IoTTelemetryLab: ЛР3 =====");
    Console.WriteLine("  1 - наповнити базу (Create)");
    Console.WriteLine("  2 - переглянути сенсори та покази (Read)");
    Console.WriteLine("  3 - перейменувати сенсор (Update)");
    Console.WriteLine("  4 - видалити сенсор (Delete, каскад)");
    Console.WriteLine("  5 - видалити покази за умовою (Delete)");
    Console.WriteLine("  6 - статистика за поверхом (варіант 1)");
    Console.Write("Оберіть пункт (порожній рядок - вихід): ");

    var choice = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(choice))
    {
        break;
    }

    Console.WriteLine();
    switch (choice)
    {
        case "1": SeedScenario.Run(context); break;
        case "2": ReadScenario.Run(context); break;
        case "3": RenameDeviceScenario.Run(context); break;
        case "4": DeleteDeviceScenario.Run(context); break;
        case "5": DeleteRecordsScenario.Run(context); break;
        case "6": FloorStatsScenario.Run(context); break;
        default: Console.WriteLine("  Невідомий пункт меню."); break;
    }
}
