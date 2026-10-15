using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

/// <summary>
/// Індивідуальний підписник (ЛР2, варіант 1): рахує Warning-стани.
/// Аналог CriticalCounterSubscriber, але для рівня Warning.
/// </summary>
public class WarningCounterSubscriber
{
    /// <summary>Кількість показів зі статусом Warning, отриманих через подію.</summary>
    public int WarningCount { get; private set; }

    /// <summary>Обробник події OnStatusEvaluated.</summary>
    /// <param name="reading">Оцінений показ.</param>
    /// <param name="status">Рівень небезпеки показу.</param>
    public void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        if (status == SafetyStatus.Warning)
        {
            WarningCount++;
        }
    }
}
