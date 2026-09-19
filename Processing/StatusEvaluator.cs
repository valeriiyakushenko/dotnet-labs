using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Рівні небезпеки показу.
/// </summary>
public enum SafetyStatus { Normal, Warning, Critical }

/// <summary>
/// Оцінка стану показу залежно від типу датчика.
/// </summary>
public static class StatusEvaluator
{
    /// <summary>
    /// Повертає рівень небезпеки для значення заданого типу датчика.
    /// </summary>
    /// <param name="type">Тип датчика.</param>
    /// <param name="value">Значення показу.</param>
    /// <returns>Normal, Warning або Critical.</returns>
    public static SafetyStatus Evaluate(SensorType type, double value) => type switch
    {
        // варіант 1: за нормальних умов температура має триматись до 45 градусів,
        // вище 60 - вже критично, за замерзання (< 10) теж вважаємо небезпечно
        SensorType.Temperature => value switch
        {
            < 10 or > 60 => SafetyStatus.Critical,
            >= 45 and <= 60 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        SensorType.Vibration => value switch
        {
            > 5.0 => SafetyStatus.Critical,
            > 2.5 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        SensorType.Voltage => value switch
        {
            < 200 or > 240 => SafetyStatus.Critical,
            < 210 or > 230 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
