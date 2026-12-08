using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Наповнення бази через репозиторій: генерує покази генератором з ЛР1, очищує й зберігає.
/// </summary>
public static class DeviceSeeder
{
    /// <summary>Створює пристрій і зберігає його очищені покази.</summary>
    /// <param name="repository">Репозиторій телеметрії.</param>
    /// <param name="deviceName">Назва нового сенсора.</param>
    /// <param name="readingCount">Скільки показів згенерувати (до очищення).</param>
    /// <param name="minValue">Нижня межа діапазону генерації.</param>
    /// <param name="maxValue">Верхня межа діапазону генерації.</param>
    /// <param name="ct">Токен скасування.</param>
    /// <returns>Кількість реально збережених показів.</returns>
    public static async Task<int> SeedAsync(ITelemetryRepository repository, string deviceName,
        int readingCount, double minValue, double maxValue, CancellationToken ct = default)
    {
        var device = await repository.AddDeviceAsync(deviceName, ct);

        var raw = TelemetryGenerator.GenerateRawBatch(deviceName, readingCount, minValue, maxValue);
        var cleaned = TelemetryCleaner.RemoveInvalid(raw).ToList();

        var records = cleaned.Select(r => new TelemetryRecord
        {
            Value = r.Value,
            Timestamp = r.Timestamp,
            Floor = Random.Shared.Next(1, 4)   // поле варіанта 1 з ЛР3: поверх 1, 2 або 3
        }).ToList();

        await repository.AddReadingsAsync(device.Id, records, ct);
        return records.Count;
    }
}
