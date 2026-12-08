namespace IoTTelemetryLab.Settings;

/// <summary>
/// Типізоване відображення секції "Telemetry" з appsettings.json (Options pattern).
/// Значення тут - запасні, якщо ключа в JSON немає.
/// </summary>
public class TelemetrySettings
{
    /// <summary>Скільки показів генерувати для кожного сенсора.</summary>
    public int ReadingCount { get; set; } = 50;

    /// <summary>Нижня межа діапазону генерації.</summary>
    public double MinValue { get; set; } = -10;

    /// <summary>Верхня межа діапазону генерації.</summary>
    public double MaxValue { get; set; } = 100;
}
