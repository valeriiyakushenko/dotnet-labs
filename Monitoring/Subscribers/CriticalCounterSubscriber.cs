using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

/// <summary>
/// Підписник зі станом: рахує критичні покази.
/// </summary>
public class CriticalCounterSubscriber
{
    /// <summary>Кількість критичних показів, отриманих через подію.</summary>
    public int CriticalCount { get; private set; }

    /// <summary>Обробник події OnStatusEvaluated.</summary>
    /// <param name="reading">Оцінений показ.</param>
    /// <param name="status">Рівень небезпеки показу.</param>
    public void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        if (status == SafetyStatus.Critical)
        {
            CriticalCount++;
        }
    }
}
