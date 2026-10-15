using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring;

/// <summary>
/// Монітор: оцінює кожен показ і сповіщає підписників про результат через подію.
/// </summary>
public class TelemetryMonitor
{
    private readonly SensorEvaluatorRegistry _registry;
    private readonly SensorType _sensorType;

    /// <summary>
    /// Подія "показ оцінено". Зовні можна тільки += / -=, викликати напряму не можна.
    /// </summary>
    public event Action<TelemetryReading, SafetyStatus>? OnStatusEvaluated;

    /// <summary>Створює монітор для заданого типу датчика.</summary>
    /// <param name="registry">Реєстр оцінювачів.</param>
    /// <param name="sensorType">Тип датчика, покази якого обробляються.</param>
    public TelemetryMonitor(SensorEvaluatorRegistry registry, SensorType sensorType)
    {
        _registry = registry;
        _sensorType = sensorType;
    }

    /// <summary>Оцінює показ і генерує подію OnStatusEvaluated.</summary>
    /// <param name="reading">Показ датчика.</param>
    public void Process(TelemetryReading reading)
    {
        var status = _registry.Evaluate(_sensorType, reading.Value);
        OnStatusEvaluated?.Invoke(reading, status);
    }
}
