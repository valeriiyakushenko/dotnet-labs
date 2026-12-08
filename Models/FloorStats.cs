namespace IoTTelemetryLab.Models;

/// <summary>
/// Результат запиту варіанта 1 (завдання А): статистика показів одного поверху.
/// </summary>
/// <param name="Floor">Поверх.</param>
/// <param name="Count">Кількість показів на поверсі.</param>
/// <param name="Min">Мінімальне значення, °C.</param>
/// <param name="Max">Максимальне значення, °C.</param>
/// <param name="HotCount">Кількість показів не нижче порога.</param>
public record FloorStats(int Floor, int Count, double Min, double Max, int HotCount);
