using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Стратегія оцінки відносної вологості, % (ЛР2, варіант 1).
/// </summary>
public class HumidityEvaluator : ISensorEvaluator
{
    /// <inheritdoc />
    public SafetyStatus Evaluate(double value) => value switch
    {
        // нижче 20% - пересихання, вище 90% - конденсат на електроніці
        < 20 or > 90 => SafetyStatus.Critical,
        // 20-30% і 80-90% - ще не аварія, але вже поза комфортною зоною
        < 30 or > 80 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}
