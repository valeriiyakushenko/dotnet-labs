namespace IoTTelemetryLab.Models;

/// <summary>
/// Типи фізичних величин, які може вимірювати датчик.
/// </summary>
public enum SensorType
{
    Temperature,
    Vibration,
    Voltage,
    Humidity   // ЛР2, варіант 1: відносна вологість, %
}
