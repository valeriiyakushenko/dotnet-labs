using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

/// <summary>
/// Підписник без стану: виводить у консоль повідомлення про критичні покази.
/// </summary>
public static class ConsoleAlertSubscriber
{
    /// <summary>Обробник події OnStatusEvaluated.</summary>
    /// <param name="reading">Оцінений показ.</param>
    /// <param name="status">Рівень небезпеки показу.</param>
    public static void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        if (status == SafetyStatus.Critical)
        {
            Console.WriteLine(
                $"[КРИТИЧНО] {reading.DeviceId} о {reading.Timestamp:HH:mm:ss}: {reading.Value}");
        }
    }
}
