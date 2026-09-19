using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Генератор тестових ("сирих") показів, що імітує помилки апаратного рівня.
/// </summary>
public static class TelemetryGenerator
{
    /// <summary>
    /// Генерує пакет показів у діапазоні [minValue; maxValue], ~10% з яких — апаратні помилки (-999 або NaN).
    /// </summary>
    /// <param name="deviceId">Ідентифікатор пристрою.</param>
    /// <param name="count">Кількість показів.</param>
    /// <param name="minValue">Мінімальне коректне значення.</param>
    /// <param name="maxValue">Максимальне коректне значення.</param>
    /// <returns>Список згенерованих показів.</returns>
    public static List<TelemetryReading> GenerateRawBatch(
        string deviceId, int count, double minValue, double maxValue)
    {
        var random = new Random();
        var readings = new List<TelemetryReading>();
        var baseTime = DateTime.UtcNow;

        for (int i = 0; i < count; i++)
        {
            // ~10% показів — апаратна помилка
            double value = random.NextDouble() < 0.1
                ? (random.Next(2) == 0 ? -999.0 : double.NaN)
                : Math.Round(minValue + random.NextDouble() * (maxValue - minValue), 2);

            readings.Add(new TelemetryReading(
                DeviceId: deviceId,
                Value: value,
                Timestamp: baseTime.AddSeconds(i * 5)));
        }

        return readings;
    }
}
