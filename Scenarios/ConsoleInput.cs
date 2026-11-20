using System.Globalization;

namespace IoTTelemetryLab.Scenarios;

/// <summary>
/// Допоміжні методи введення з консолі з перевіркою.
/// </summary>
public static class ConsoleInput
{
    /// <summary>Зчитує дробове число (крапка або кома як роздільник).</summary>
    /// <param name="prompt">Текст запрошення.</param>
    /// <param name="value">Зчитане число.</param>
    /// <returns>true, якщо введено коректне число.</returns>
    public static bool TryReadDouble(string prompt, out double value)
    {
        Console.Write(prompt);
        // Приймаємо і крапку, і кому як десятковий роздільник
        var text = Console.ReadLine()?.Trim().Replace(',', '.');

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            Console.WriteLine("  Потрібно ввести число (наприклад, 25.5).");
            return false;
        }

        return true;
    }

    /// <summary>Зчитує дату у форматі yyyy-MM-dd або yyyy-MM-dd HH:mm.</summary>
    /// <param name="prompt">Текст запрошення.</param>
    /// <param name="value">Зчитана дата.</param>
    /// <returns>true, якщо дата коректна.</returns>
    public static bool TryReadDate(string prompt, out DateTime value)
    {
        Console.Write(prompt);
        var text = Console.ReadLine()?.Trim();
        string[] formats = { "yyyy-MM-dd HH:mm", "yyyy-MM-dd" };

        if (!DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out value))
        {
            Console.WriteLine("  Невірний формат дати. Приклад: 2026-10-19 14:30");
            return false;
        }

        return true;
    }
}
