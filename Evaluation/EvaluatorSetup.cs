using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Конфігурація реєстру стандартними оцінювачами.
/// </summary>
public static class EvaluatorSetup
{
    /// <summary>Створює реєстр із оцінювачами температури, вібрації та напруги.</summary>
    /// <returns>Заповнений реєстр стратегій.</returns>
    public static SensorEvaluatorRegistry CreateDefaultRegistry()
    {
        var registry = new SensorEvaluatorRegistry();

        registry.Register(SensorType.Temperature, new TemperatureEvaluator());
        registry.Register(SensorType.Vibration, new VibrationEvaluator());
        registry.Register(SensorType.Voltage, new VoltageEvaluator());

        return registry;
    }
}
