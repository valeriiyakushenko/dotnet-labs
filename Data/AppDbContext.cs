using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Робочий сеанс з базою даних SQLite.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>Налаштування (провайдер, рядок підключення, журнал) надходять з DI-контейнера.</summary>
    /// <param name="options">Параметри контексту.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>Таблиця пристроїв.</summary>
    public DbSet<Device> Devices => Set<Device>();

    /// <summary>Таблиця показів.</summary>
    public DbSet<TelemetryRecord> Records => Set<TelemetryRecord>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>()
            .Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<TelemetryRecord>()
            .HasOne(r => r.Device)
            .WithMany(d => d.Records)
            .HasForeignKey(r => r.DeviceId);
    }
}
