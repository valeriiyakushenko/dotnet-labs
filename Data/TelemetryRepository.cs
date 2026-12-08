using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Реалізація репозиторію поверх AppDbContext.
/// </summary>
public class TelemetryRepository : ITelemetryRepository
{
    private readonly AppDbContext _context;

    /// <summary>Створює репозиторій для заданого контексту.</summary>
    /// <param name="context">Контекст бази даних.</param>
    public TelemetryRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<Device> AddDeviceAsync(string name, CancellationToken ct = default)
    {
        var device = new Device { Name = name };
        _context.Devices.Add(device);
        await _context.SaveChangesAsync(ct);
        return device;
    }

    /// <inheritdoc />
    public async Task AddReadingsAsync(int deviceId, IEnumerable<TelemetryRecord> readings,
        CancellationToken ct = default)
    {
        // ToList() фіксує колекцію: ледачий LINQ-запит при другому переборі створив би нові об'єкти
        var list = readings.ToList();
        foreach (var r in list)
        {
            r.DeviceId = deviceId;
        }

        _context.Records.AddRange(list);
        await _context.SaveChangesAsync(ct);
    }

    /// <inheritdoc />
    public async Task<List<Device>> GetAllDevicesAsync(CancellationToken ct = default)
        => await _context.Devices
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .ToListAsync(ct);

    /// <inheritdoc />
    public async Task<Device?> GetDeviceWithRecordsAsync(int id, CancellationToken ct = default)
        => await _context.Devices
            .Include(d => d.Records)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    /// <inheritdoc />
    public async Task<int> CountRecordsAsync(int deviceId, CancellationToken ct = default)
        => await _context.Records.CountAsync(r => r.DeviceId == deviceId, ct);

    /// <inheritdoc />
    public async Task<List<DeviceSummary>> GetSummariesAsync(CancellationToken ct = default)
        => await _context.Devices
            .OrderBy(d => d.Id)
            .Select(d => new DeviceSummary(d.Id, d.Name, d.Records.Count))
            .ToListAsync(ct);

    /// <inheritdoc />
    public async Task<bool> RenameDeviceAsync(int id, string newName, CancellationToken ct = default)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == id, ct); // з відстеженням
        if (device is null) return false;

        device.Name = newName;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteDeviceAsync(int id, CancellationToken ct = default)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (device is null) return false;

        _context.Devices.Remove(device);   // покази видаляються каскадом (ЛР3)
        await _context.SaveChangesAsync(ct);
        return true;
    }

    /// <inheritdoc />
    public async Task<FloorStats?> GetFloorStatsAsync(int floor, double hotThreshold,
        CancellationToken ct = default)
        // запит з ЛР3 (Where + Count/Min/Max/Count) тепер одним SQL: GroupBy за поверхом
        // і проєкція в record. Порожній поверх дає 0 груп, тобто null, а не виняток з Min
        => await _context.Records
            .Where(r => r.Floor == floor)
            .GroupBy(r => r.Floor)
            .Select(g => new FloorStats(
                g.Key,
                g.Count(),
                g.Min(r => r.Value),
                g.Max(r => r.Value),
                g.Count(r => r.Value >= hotThreshold)))
            .FirstOrDefaultAsync(ct);

    /// <inheritdoc />
    public async Task<Device?> GetDeviceWithFloorRecordsAsync(int deviceId, int floor,
        CancellationToken ct = default)
        // Include з фільтром: у Records потрапляють лише покази поверху, відсортовані від новіших
        => await _context.Devices
            .AsNoTracking()
            .Include(d => d.Records
                .Where(r => r.Floor == floor)
                .OrderByDescending(r => r.Timestamp))
            .FirstOrDefaultAsync(d => d.Id == deviceId, ct);
}
