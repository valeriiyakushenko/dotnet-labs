namespace IoTTelemetryLab.Models;

/// <summary>
/// Сутність пристрою (сенсора). Один пристрій має багато показів (зв'язок 1:M).
/// </summary>
public class Device
{
    /// <summary>Первинний ключ.</summary>
    public int Id { get; set; }

    /// <summary>Назва сенсора (обов'язкова, до 100 символів).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Навігаційна властивість: покази цього сенсора.</summary>
    public List<TelemetryRecord> Records { get; set; } = new();
}
