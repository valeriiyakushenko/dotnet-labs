using IoTTelemetryLab.Data;
using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Monitoring;
using IoTTelemetryLab.Monitoring.Subscribers;
using IoTTelemetryLab.Processing;

const string deviceId = "sensor-07";
const SensorType sensorType = SensorType.Humidity;

// Завдання А: новий тип датчика - лише новий клас і один рядок Register
var registry = EvaluatorSetup.CreateDefaultRegistry();
registry.Register(SensorType.Humidity, new HumidityEvaluator());

var monitor = new TelemetryMonitor(registry, sensorType);

var counter = new CriticalCounterSubscriber();
var warningCounter = new WarningCounterSubscriber();

// Multicast: три незалежних підписники на одну подію
monitor.OnStatusEvaluated += ConsoleAlertSubscriber.OnStatusEvaluated;
monitor.OnStatusEvaluated += counter.OnStatusEvaluated;
monitor.OnStatusEvaluated += warningCounter.OnStatusEvaluated;

// вологість 0-100%, щоб потрапляли і Warning, і Critical
var rawData = TelemetryGenerator.GenerateRawBatch(deviceId, count: 50, minValue: 0, maxValue: 100);
var cleaned = TelemetryCleaner.RemoveInvalid(rawData).ToList();
Console.WriteLine($"Отримано показів: {rawData.Count}, після очищення: {cleaned.Count}\n");

foreach (var reading in cleaned)
{
    monitor.Process(reading);
}

Console.WriteLine($"\nВсього критичних станів зафіксовано лічильником: {counter.CriticalCount}");
Console.WriteLine($"Всього Warning-станів зафіксовано лічильником: {warningCounter.WarningCount}");
Console.WriteLine($"Перевірка CountByStatus: Critical = " +
    $"{TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Critical, registry)}, " +
    $"Warning = {TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Warning, registry)}");

// Завдання Б: той самий оцінювач, але через Func (лямбда замість класу)
Func<double, SafetyStatus> humidityFunc = value => value switch
{
    < 20 or > 90 => SafetyStatus.Critical,
    < 30 or > 80 => SafetyStatus.Warning,
    _ => SafetyStatus.Normal
};

var classEvaluator = new HumidityEvaluator();
int mismatches = cleaned.Count(r => classEvaluator.Evaluate(r.Value) != humidityFunc(r.Value));

// замінюємо в реєстрі клас на лямбду і проганяємо ті самі дані ще раз
registry.Register(SensorType.Humidity, humidityFunc);

var funcMonitor = new TelemetryMonitor(registry, sensorType);
var funcCounter = new CriticalCounterSubscriber();
var funcWarningCounter = new WarningCounterSubscriber();
funcMonitor.OnStatusEvaluated += funcCounter.OnStatusEvaluated;
funcMonitor.OnStatusEvaluated += funcWarningCounter.OnStatusEvaluated;

foreach (var reading in cleaned)
{
    funcMonitor.Process(reading);
}

Console.WriteLine($"\nОцінювач через Func: Critical = {funcCounter.CriticalCount}, " +
    $"Warning = {funcWarningCounter.WarningCount}");
Console.WriteLine($"Розбіжностей між класом і Func: {mismatches} з {cleaned.Count}");

// ручна перевірка граничних значень
double[] testValues = { 15, 20, 25, 30, 50, 80, 85, 90, 95 };
Console.WriteLine("\nПеревірка порогів (клас / Func):");
foreach (var v in testValues)
{
    Console.WriteLine($"  {v,3}% -> {classEvaluator.Evaluate(v),-8} / {humidityFunc(v)}");
}
