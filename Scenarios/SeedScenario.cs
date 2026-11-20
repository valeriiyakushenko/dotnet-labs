using IoTTelemetryLab.Data;

namespace IoTTelemetryLab.Scenarios;

/// <summary>
/// Крок 5 (Create): інтерактивне наповнення бази сенсорами та їх показами.
/// </summary>
public static class SeedScenario
{
    // Параметри генерації показів (діапазон з таблиці варіантів ЛР3, варіант 1)
    private const int ReadingCount = 50;
    private const double MinValue = -10;
    private const double MaxValue = 100;

    /// <summary>Запускає сценарій.</summary>
    /// <param name="context">Контекст бази даних.</param>
    public static void Run(AppDbContext context)
    {
        Console.WriteLine("=== Наповнення бази телеметрією ===");
        Console.WriteLine("Введіть назву сенсора (порожній рядок - завершити введення).\n");

        while (true)
        {
            Console.Write("Назва сенсора: ");
            var name = Console.ReadLine()?.Trim();

            // Порожній ввід - вихід з циклу
            if (string.IsNullOrEmpty(name))
            {
                break;
            }

            // Перевірка: не створюємо дублікат пристрою з такою самою назвою
            var exists = context.Devices.Any(d => d.Name == name);
            if (exists)
            {
                Console.WriteLine($"  Сенсор '{name}' уже є в базі, пропускаємо.\n");
                continue;
            }

            DeviceSeeder.SeedDevice(context, name, ReadingCount, MinValue, MaxValue);
            var savedCount = context.Records.Count(r => r.Device.Name == name);
            Console.WriteLine($"  Сенсор '{name}' створено, додано показів до БД: {savedCount}.\n");
        }

        // === Підсумок: що зараз є в базі ===
        var devices = context.Devices.ToList();
        Console.WriteLine($"Усього сенсорів у базі: {devices.Count}");

        foreach (var device in devices)
        {
            // Рахуємо записи окремим запитом до Records:
            // device.Records без .Include() порожня (це тема Л7)
            var recordsCount = context.Records.Count(r => r.DeviceId == device.Id);
            Console.WriteLine($"  Id={device.Id}, Name={device.Name}, показів: {recordsCount}");
        }
    }
}
