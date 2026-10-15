using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Стратегія оцінки вібрації, мм/с.
/// </summary>
public class VibrationEvaluator : ISensorEvaluator
{
    /// <inheritdoc />
    public SafetyStatus Evaluate(double value) => value switch
    {
        > 5.0 => SafetyStatus.Critical,
        > 2.5 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}
