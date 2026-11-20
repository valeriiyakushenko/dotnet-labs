namespace IoTTelemetryLab.Models;

/// <summary>
/// Сутність показу, що зберігається в базі. На відміну від TelemetryReading з ЛР1
/// це мутабельний class: EF Core має змогу змінювати й відстежувати його властивості.
/// </summary>
public class TelemetryRecord
{
    /// <summary>Первинний ключ.</summary>
    public int Id { get; set; }

    /// <summary>Значення показу.</summary>
    public double Value { get; set; }

    /// <summary>Час вимірювання (UTC).</summary>
    public DateTime Timestamp { get; set; }

    /// <summary>Поверх, на якому встановлено датчик (ЛР3, варіант 1): 1, 2 або 3.</summary>
    public int Floor { get; set; }

    /// <summary>Зовнішній ключ на Device.</summary>
    public int DeviceId { get; set; }

    /// <summary>Навігаційна властивість на пристрій.</summary>
    public Device Device { get; set; } = null!;
}
