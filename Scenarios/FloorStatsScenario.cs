using IoTTelemetryLab.Data;

namespace IoTTelemetryLab.Scenarios;

/// <summary>
/// Крок 10, індивідуальне завдання (варіант 1): для поверху, який вводить користувач, -
/// мінімум, максимум і кількість показів >= 50 °C.
/// </summary>
public static class FloorStatsScenario
{
    private const int SensorCount = 5;
    private const int ReadingCount = 50;
    private const double MinValue = -10;     // діапазон генерації з таблиці варіантів
    private const double MaxValue = 100;
    private const double HotThreshold = 50;  // цікавлять покази >= 50 °C

    /// <summary>Запускає сценарій.</summary>
    /// <param name="context">Контекст бази даних.</param>
    public static void Run(AppDbContext context)
    {
        // === Наповнення: 5 сенсорів по ~50 показів ===
        Console.WriteLine("=== Наповнення бази ===");

        for (var i = 1; i <= SensorCount; i++)
        {
            var name = $"sensor-{i:D2}";

            // Не створюємо дублікат, якщо програму запускають повторно
            if (context.Devices.Any(d => d.Name == name))
            {
                Console.WriteLine($"  '{name}' уже є в базі, пропускаємо.");
                continue;
            }

            DeviceSeeder.SeedDevice(context, name, ReadingCount, MinValue, MaxValue);

            // Фактичну кількість беремо з бази: генератор сам відсіює частину показів
            var saved = context.Records.Count(r => r.Device.Name == name);
            Console.WriteLine($"  '{name}': згенеровано {ReadingCount}, збережено {saved}");
        }

        // === Запит за поверхом, який вводить користувач ===
        while (true)
        {
            Console.Write("\nВведіть поверх (1-3, порожній рядок - вихід): ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                break;
            }

            if (!int.TryParse(input, out var floor))
            {
                Console.WriteLine("  Потрібно ввести ціле число.");
                continue;
            }

            // Where: лише покази цього поверху. Це ще IQueryable - до бази не звертались
            var floorRecords = context.Records.Where(r => r.Floor == floor);

            // Min/Max на порожній вибірці кидають InvalidOperationException,
            // тому спочатку перевіряємо, чи є взагалі дані (SQL COUNT)
            var total = floorRecords.Count();
            if (total == 0)
            {
                Console.WriteLine($"  Для поверху {floor} немає даних.");
                continue;
            }

            var min = floorRecords.Min(r => r.Value);                       // SQL MIN
            var max = floorRecords.Max(r => r.Value);                       // SQL MAX
            var hot = floorRecords.Count(r => r.Value >= HotThreshold);     // SQL COUNT ... WHERE

            Console.WriteLine($"\n=== Поверх {floor}: показів {total} ===");
            Console.WriteLine($"  Мінімум:  {min,7:F2} °C");
            Console.WriteLine($"  Максимум: {max,7:F2} °C");
            Console.WriteLine($"  Показів >= {HotThreshold} °C: {hot}");
        }
    }
}
