namespace IoTTelemetryLab.Models;

/// <summary>
/// Результат проєкції: пристрій і кількість його показів (лише для читання).
/// </summary>
public record DeviceSummary(int Id, string Name, int RecordsCount);
