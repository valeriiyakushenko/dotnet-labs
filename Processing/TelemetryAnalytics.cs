using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Аналітичні запити над очищеними показами.
/// </summary>
public static class TelemetryAnalytics
{
    /// <summary>Рахує покази із заданим рівнем небезпеки.</summary>
    /// <param name="readings">Очищений потік показів.</param>
    /// <param name="type">Тип датчика.</param>
    /// <param name="target">Шуканий рівень небезпеки.</param>
    /// <param name="registry">Реєстр оцінювачів.</param>
    /// <returns>Кількість показів з рівнем <paramref name="target"/>.</returns>
    public static int CountByStatus(
        IEnumerable<TelemetryReading> readings,
        SensorType type,
        SafetyStatus target,
        SensorEvaluatorRegistry registry)
    {
        return readings.Count(r => registry.Evaluate(type, r.Value) == target);
    }

    // рахуємо скільки разів зустрічається мінімальне значення в вибірці (Min + Count)
    /// <summary>Рахує, скільки показів мають мінімальне значення серед усіх показів.</summary>
    /// <param name="readings">Очищений потік показів.</param>
    /// <returns>Кількість показів з мінімальним значенням, або 0 якщо показів немає.</returns>
    public static int CountMinValueReadings(IEnumerable<TelemetryReading> readings)
    {
        var readingList = readings.ToList();
        if (readingList.Count == 0)
        {
            return 0;
        }

        double minValue = readingList.Min(r => r.Value);
        return readingList.Count(r => r.Value == minValue);
    }

    /// <summary>Ковзне середнє за вікном з N показів.</summary>
    /// <param name="readings">Очищений потік показів.</param>
    /// <param name="windowSize">Розмір вікна.</param>
    /// <returns>Послідовність середніх значень для кожного вікна.</returns>
    public static IEnumerable<double> MovingAverage(
        IEnumerable<TelemetryReading> readings, int windowSize)
    {
        var values = readings.Select(r => r.Value).ToList();

        for (int i = 0; i <= values.Count - windowSize; i++)
        {
            yield return values.Skip(i).Take(windowSize).Average();
        }
    }
}
