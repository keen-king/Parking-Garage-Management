using Microsoft.EntityFrameworkCore;
using ParkingGarageApi.Data.Entities;

namespace ParkingGarageApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Floor> Floors => Set<Floor>();
    public DbSet<Bay> Bays => Set<Bay>();
    public DbSet<ParkingSpot> ParkingSpots => Set<ParkingSpot>();
    public DbSet<Car> Cars => Set<Car>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bay>()
            .HasOne(b => b.Floor)
            .WithMany(f => f.Bays)
            .HasForeignKey(b => b.FloorId);

        modelBuilder.Entity<ParkingSpot>()
            .HasOne(s => s.Floor)
            .WithMany(f => f.Spots)
            .HasForeignKey(s => s.FloorId);

        modelBuilder.Entity<ParkingSpot>()
            .HasOne(s => s.Bay)
            .WithMany(b => b.Spots)
            .HasForeignKey(s => s.BayId);

        modelBuilder.Entity<Car>()
            .HasOne(c => c.AssignedSpot)
            .WithOne(s => s.Car)
            .HasForeignKey<Car>(c => c.AssignedSpotId);

        modelBuilder.Entity<Car>()
            .HasIndex(c => c.LicensePlate);
    }
}
