using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Контракт доступу до даних телеметрії. Код, що його використовує, не залежить від EF Core.
/// </summary>
public interface ITelemetryRepository
{
    /// <summary>Створює пристрій із заданою назвою.</summary>
    Task<Device> AddDeviceAsync(string name, CancellationToken ct = default);

    /// <summary>Зберігає покази для пристрою.</summary>
    Task AddReadingsAsync(int deviceId, IEnumerable<TelemetryRecord> readings, CancellationToken ct = default);

    /// <summary>Усі пристрої (без показів), впорядковані за Id.</summary>
    Task<List<Device>> GetAllDevicesAsync(CancellationToken ct = default);

    /// <summary>Пристрій разом з усіма показами або null.</summary>
    Task<Device?> GetDeviceWithRecordsAsync(int id, CancellationToken ct = default);

    /// <summary>Кількість показів пристрою.</summary>
    Task<int> CountRecordsAsync(int deviceId, CancellationToken ct = default);

    /// <summary>Id, назва і кількість показів кожного пристрою одним запитом.</summary>
    Task<List<DeviceSummary>> GetSummariesAsync(CancellationToken ct = default);

    /// <summary>Перейменовує пристрій; false, якщо пристрій не знайдено.</summary>
    Task<bool> RenameDeviceAsync(int id, string newName, CancellationToken ct = default);

    /// <summary>Видаляє пристрій (покази - каскадом); false, якщо пристрій не знайдено.</summary>
    Task<bool> DeleteDeviceAsync(int id, CancellationToken ct = default);

    // ===== Варіант 1 (поле Floor з ЛР3) =====

    /// <summary>
    /// Завдання А: для поверху - кількість, мінімум, максимум і кількість показів >= порога.
    /// Повертає null, якщо на поверсі немає жодного показу.
    /// </summary>
    Task<FloorStats?> GetFloorStatsAsync(int floor, double hotThreshold, CancellationToken ct = default);

    /// <summary>
    /// Завдання Б: пристрій лише з показами вказаного поверху, найновіші першими.
    /// Повертає null, якщо пристрій не знайдено.
    /// </summary>
    Task<Device?> GetDeviceWithFloorRecordsAsync(int deviceId, int floor, CancellationToken ct = default);
}
