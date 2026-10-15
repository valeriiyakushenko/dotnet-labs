using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Реєстр стратегій: відповідність між типом датчика та його оцінювачем (замість switch по типу).
/// </summary>
public class SensorEvaluatorRegistry
{
    private readonly Dictionary<SensorType, ISensorEvaluator> _evaluators = new();

    /// <summary>Реєструє (або замінює) оцінювач-клас для типу датчика.</summary>
    /// <param name="type">Тип датчика.</param>
    /// <param name="evaluator">Стратегія оцінки.</param>
    public void Register(SensorType type, ISensorEvaluator evaluator)
    {
        _evaluators[type] = evaluator;
    }

    /// <summary>Реєструє (або замінює) оцінювач, заданий лямбдою чи посиланням на метод.</summary>
    /// <param name="type">Тип датчика.</param>
    /// <param name="evaluatorFunc">Функція оцінки значення.</param>
    public void Register(SensorType type, Func<double, SafetyStatus> evaluatorFunc)
    {
        // обгортаємо Func в адаптер, тому Evaluate нижче не потребує жодних змін
        _evaluators[type] = new FuncSensorEvaluator(evaluatorFunc);
    }

    /// <summary>Оцінює значення показу оцінювачем, зареєстрованим для типу датчика.</summary>
    /// <param name="type">Тип датчика.</param>
    /// <param name="value">Значення показу.</param>
    /// <returns>Рівень небезпеки.</returns>
    /// <exception cref="InvalidOperationException">Якщо для типу немає оцінювача.</exception>
    public SafetyStatus Evaluate(SensorType type, double value)
    {
        if (!_evaluators.TryGetValue(type, out var evaluator))
        {
            throw new InvalidOperationException(
                $"Немає зареєстрованого оцінювача для типу {type}");
        }

        return evaluator.Evaluate(value);
    }
}
