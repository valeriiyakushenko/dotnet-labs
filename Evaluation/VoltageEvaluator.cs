using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Стратегія оцінки напруги, В.
/// </summary>
public class VoltageEvaluator : ISensorEvaluator
{
    /// <inheritdoc />
    public SafetyStatus Evaluate(double value) => value switch
    {
        < 200 or > 240 => SafetyStatus.Critical,
        < 210 or > 230 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}
