using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Адаптер: обгортає делегат Func&lt;double, SafetyStatus&gt; в ISensorEvaluator,
/// щоб лямбду можна було зберігати в реєстрі поряд із класами-стратегіями.
/// </summary>
public class FuncSensorEvaluator : ISensorEvaluator
{
    private readonly Func<double, SafetyStatus> _evaluatorFunc;

    /// <summary>Створює адаптер для заданої функції оцінки.</summary>
    /// <param name="evaluatorFunc">Функція, що повертає рівень небезпеки за значенням.</param>
    public FuncSensorEvaluator(Func<double, SafetyStatus> evaluatorFunc)
    {
        _evaluatorFunc = evaluatorFunc ?? throw new ArgumentNullException(nameof(evaluatorFunc));
    }

    /// <inheritdoc />
    public SafetyStatus Evaluate(double value) => _evaluatorFunc(value);
}
