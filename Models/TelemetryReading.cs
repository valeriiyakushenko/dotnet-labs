namespace IoTTelemetryLab.Models;

/// <summary>
/// Один показ датчика: ідентифікатор пристрою, виміряне значення та час вимірювання.
/// readonly record struct — незмінний легкий value type для великої кількості показів.
/// </summary>
public readonly record struct TelemetryReading(
    string DeviceId,
    double Value,
    DateTime Timestamp);
