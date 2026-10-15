using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Контракт стратегії оцінки: перетворює значення показу на рівень небезпеки.
/// </summary>
public interface ISensorEvaluator
{
    /// <summary>Оцінює значення показу.</summary>
    /// <param name="value">Значення показу.</param>
    /// <returns>Normal, Warning або Critical.</returns>
    SafetyStatus Evaluate(double value);
}
