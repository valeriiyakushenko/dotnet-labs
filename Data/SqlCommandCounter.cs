namespace IoTTelemetryLab.Data;

/// <summary>
/// Діагностичний помічник: рахує SQL-команди, виконані EF Core (за журналом LogTo).
/// </summary>
public static class SqlCommandCounter
{
    /// <summary>Кількість виконаних команд з моменту останнього Reset.</summary>
    public static int Count { get; private set; }

    /// <summary>Обнуляє лічильник.</summary>
    public static void Reset() => Count = 0;

    /// <summary>Обробник повідомлень журналу EF Core.</summary>
    /// <param name="message">Текст повідомлення.</param>
    public static void OnLog(string message)
    {
        if (message.Contains("Executed DbCommand"))
        {
            Count++;
        }
    }
}
