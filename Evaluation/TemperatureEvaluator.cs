using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Стратегія оцінки температури, °C (пороги варіанта 1 з ЛР1).
/// </summary>
public class TemperatureEvaluator : ISensorEvaluator
{
    /// <inheritdoc />
    public SafetyStatus Evaluate(double value) => value switch
    {
        < 10 or > 60 => SafetyStatus.Critical,
        >= 45 and <= 60 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}
