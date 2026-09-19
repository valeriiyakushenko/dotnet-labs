using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

const string deviceId = "sensor-07";
const SensorType sensorType = SensorType.Temperature;

// Генеруємо "сирі" дані з апаратними помилками
var rawData = TelemetryGenerator.GenerateRawBatch(deviceId, count: 50, minValue: -10, maxValue: 80);
Console.WriteLine($"Отримано показів: {rawData.Count}");

// Базова частина: очищення
var cleaned = TelemetryCleaner.RemoveInvalid(rawData).ToList();
Console.WriteLine($"Після очищення: {cleaned.Count}");

// Індивідуальне аналітичне завдання (варіант 1): мінімальні значення + критичні покази
int minValueCount = TelemetryAnalytics.CountMinValueReadings(cleaned);
int criticalCount = TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Critical);
Console.WriteLine($"Показів з мінімальним значенням: {minValueCount}, критичних показів: {criticalCount}");
