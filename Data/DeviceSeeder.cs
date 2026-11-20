using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Наповнення бази: генерує покази генератором з ЛР1, очищує їх і зберігає разом з пристроєм.
/// </summary>
public static class DeviceSeeder
{
    /// <summary>Створює пристрій і зберігає для нього очищені згенеровані покази.</summary>
    /// <param name="context">Контекст бази даних.</param>
    /// <param name="deviceName">Назва нового сенсора.</param>
    /// <param name="readingCount">Скільки показів згенерувати (до очищення).</param>
    /// <param name="minValue">Нижня межа діапазону генерації.</param>
    /// <param name="maxValue">Верхня межа діапазону генерації.</param>
    public static void SeedDevice(AppDbContext context, string deviceName, int readingCount,
        double minValue, double maxValue)
    {
        var device = new Device { Name = deviceName };
        context.Devices.Add(device);
        context.SaveChanges();

        var rawData = TelemetryGenerator.GenerateRawBatch(deviceName, readingCount, minValue, maxValue);
        var cleaned = TelemetryCleaner.RemoveInvalid(rawData);

        foreach (var reading in cleaned)
        {
            device.Records.Add(new TelemetryRecord
            {
                Value = reading.Value,
                Timestamp = reading.Timestamp,
                DeviceId = device.Id,
                Floor = Random.Shared.Next(1, 4)   // випадково 1, 2 або 3 (верхня межа не входить)
            });
        }

        context.SaveChanges();
    }
}
