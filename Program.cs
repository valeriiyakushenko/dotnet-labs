using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// ===== ФАЗА 1. РЕЄСТРАЦІЯ СЛУЖБ =====

// [1] Builder: конфігурація (appsettings.json, змінні середовища, аргументи),
//     журналювання та порожній контейнер builder.Services
var builder = Host.CreateApplicationBuilder(args);

// [2] Рядок підключення з appsettings.json; шлях до файлу бази робимо
//     абсолютним (відносно папки з програмою)
var csb = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Не знайдено ConnectionStrings:Default в appsettings.json"));
csb.DataSource = Path.Combine(AppContext.BaseDirectory, csb.DataSource);

// [3] AppDbContext: як створювати контекст (замінює колишній OnConfiguring)
builder.Services.AddDbContext<AppDbContext>(options => options
    .UseSqlite(csb.ConnectionString)
    .LogTo(SqlCommandCounter.OnLog,
           new[] { DbLoggerCategory.Database.Command.Name },
           LogLevel.Information));

// [4] Репозиторій: "хто просить ITelemetryRepository, отримує TelemetryRepository"
builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();

// [5] Налаштування: секція "Telemetry" з JSON -> клас TelemetrySettings
builder.Services.Configure<TelemetrySettings>(builder.Configuration.GetSection("Telemetry"));

// ===== ФАЗА 2. ПОБУДОВА =====

// [6] Реєстрації зафіксовано, контейнер створено
using var host = builder.Build();

// ===== ФАЗА 3. ВИКОРИСТАННЯ =====

// [7] Scoped-служби живуть у межах scope; у консольному застосунку створюємо його вручну
using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;

// [8] Створюємо базу й застосовуємо міграції (не залежить від dotnet ef database update)
await services.GetRequiredService<AppDbContext>().Database.MigrateAsync();

// [9] Просимо в контейнера готові об'єкти
var repository = services.GetRequiredService<ITelemetryRepository>();
var settings = services.GetRequiredService<IOptions<TelemetrySettings>>().Value;

// [10] Наповнення (лише якщо база порожня), параметри беремо з конфігурації
if ((await repository.GetAllDevicesAsync()).Count == 0)
{
    foreach (var name in new[] { "sensor-07", "sensor-12", "sensor-19" })
    {
        var saved = await DeviceSeeder.SeedAsync(
            repository, name, settings.ReadingCount, settings.MinValue, settings.MaxValue);
        Console.WriteLine($"Створено '{name}'. Згенеровано: {settings.ReadingCount}, збережено: {saved}");
    }
}

// === Демонстрація 1: N+1, окремий запит на кожен пристрій ===
Console.WriteLine("\n--- N+1 ---");
SqlCommandCounter.Reset();
var devices = await repository.GetAllDevicesAsync();
foreach (var d in devices)
{
    var count = await repository.CountRecordsAsync(d.Id);
    Console.WriteLine($"  {d.Name}: {count}");
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

// === Демонстрація 2: проєкція, той самий результат одним запитом ===
Console.WriteLine("\n--- Проєкція ---");
SqlCommandCounter.Reset();
var summaries = await repository.GetSummariesAsync();
foreach (var s in summaries)
{
    Console.WriteLine($"  {s.Name}: {s.RecordsCount}");
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

// === Демонстрація 3: Include, пристрій разом з усіма показами ===
Console.WriteLine("\n--- Include ---");
SqlCommandCounter.Reset();
var withRecords = await repository.GetDeviceWithRecordsAsync(summaries[0].Id);
Console.WriteLine($"  '{withRecords?.Name}': показів {withRecords?.Records.Count}, SQL-команд: {SqlCommandCounter.Count}");

// === Демонстрація 4: CRUD на тимчасовому пристрої (стан бази не змінюється) ===
Console.WriteLine("\n--- CRUD ---");
var temp = await repository.AddDeviceAsync("temp-sensor");
await repository.RenameDeviceAsync(temp.Id, "temp-sensor-renamed");
Console.WriteLine($"  Видалено: {await repository.DeleteDeviceAsync(temp.Id)}");

// ===== Варіант 1 =====
const double HotThreshold = 50;   // покази >= 50 °C (як у ЛР3)
const int DemoFloor = 2;

// --- Завдання А: статистика за поверхом (запит з ЛР3, тепер асинхронно й одним SQL) ---
Console.WriteLine("\n--- Варіант 1 (А): статистика за поверхом ---");
foreach (var floor in new[] { 1, 2, 3, 5 })   // 5 - поверху немає, перевірка порожньої вибірки
{
    SqlCommandCounter.Reset();
    var stats = await repository.GetFloorStatsAsync(floor, HotThreshold);

    if (stats is null)
    {
        Console.WriteLine($"  Поверх {floor}: немає даних, SQL-команд: {SqlCommandCounter.Count}");
        continue;
    }

    Console.WriteLine($"  Поверх {stats.Floor}: показів {stats.Count}, мін {stats.Min:F2}, макс {stats.Max:F2}, " +
                      $">= {HotThreshold} °C: {stats.HotCount}, SQL-команд: {SqlCommandCounter.Count}");
}

// --- Завдання Б: пристрій лише з показами поверху, найновіші першими (Include з фільтром) ---
Console.WriteLine($"\n--- Варіант 1 (Б): '{summaries[0].Name}', лише покази поверху {DemoFloor} ---");
SqlCommandCounter.Reset();
var floorDevice = await repository.GetDeviceWithFloorRecordsAsync(summaries[0].Id, DemoFloor);
var commands = SqlCommandCounter.Count;

if (floorDevice is null)
{
    Console.WriteLine("  Пристрій не знайдено.");
}
else
{
    Console.WriteLine($"  Показів поверху {DemoFloor}: {floorDevice.Records.Count} з {summaries[0].RecordsCount}, SQL-команд: {commands}");
    foreach (var r in floorDevice.Records.Take(5))
    {
        Console.WriteLine($"    {r.Timestamp:yyyy-MM-dd HH:mm:ss}  {r.Value,7:F2} °C  (поверх {r.Floor})");
    }
    if (floorDevice.Records.Count > 5)
    {
        Console.WriteLine($"    ... та ще {floorDevice.Records.Count - 5}");
    }
}

// порожні вибірки: поверху немає і пристрою немає - без винятків
var noFloor = await repository.GetDeviceWithFloorRecordsAsync(summaries[0].Id, 5);
var noDevice = await repository.GetDeviceWithFloorRecordsAsync(999, DemoFloor);
Console.WriteLine($"  Поверх 5: показів {noFloor?.Records.Count}; пристрій Id=999: {(noDevice is null ? "не знайдено" : noDevice.Name)}");
