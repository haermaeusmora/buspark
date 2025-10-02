using Microsoft.EntityFrameworkCore;
using bus_park.Models;
using System.Reflection.Emit;

namespace bus_park.Context
{
    public class busparkContext : DbContext
    {
        public DbSet<Bus> Buses { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<Profession> Professions { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<VehicleType> VehicleTypes { get; set; }
        public DbSet<FuelType> FuelTypes { get; set; }
        public DbSet<Transportation> Transportations { get; set; }

        public busparkContext()
        {
            Database.EnsureCreated();
        }

        public busparkContext(DbContextOptions<busparkContext> options)
    : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=bus_park_db;Username=app;Password=123456789;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Bus>(entity =>
            {
                entity.HasIndex(b => b.LicensePlate)
                      .IsUnique();

                entity.Property(b => b.Status)
                      .HasDefaultValue(BusStatus.InPark);

                entity.Property(b => b.IsDeleted)
                      .HasDefaultValue(false);

                entity.HasOne(b => b.Brand)
                      .WithMany(br => br.Buses)
                      .HasForeignKey(b => b.BrandId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.VehicleType)
                      .WithMany(vt => vt.Buses)
                      .HasForeignKey(b => b.VehicleTypeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.FuelType)
                      .WithMany(ft => ft.Buses)
                      .HasForeignKey(b => b.FuelTypeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(b => b.Transportations)
                      .WithOne(t => t.Bus)
                      .HasForeignKey(t => t.BusId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Driver>(entity =>
            {
                entity.HasIndex(d => d.LicenseNumber)
                      .IsUnique();

                entity.HasOne(d => d.Profession)
                      .WithMany(p => p.Drivers)
                      .HasForeignKey(d => d.ProfessionId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Bus)
                      .WithMany(b => b.Drivers)
                      .HasForeignKey(d => d.BusId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Route>(entity =>
            {
                entity.HasIndex(r => r.RouteNumber)
                      .IsUnique();
            });

            modelBuilder.Entity<Transportation>(entity =>
            {
                entity.HasOne(t => t.Bus)
                      .WithMany(b => b.Transportations)
                      .HasForeignKey(t => t.BusId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Route)
                      .WithMany(r => r.Transportations)
                      .HasForeignKey(t => t.RouteId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Profession>(entity =>
            {
                entity.HasIndex(p => p.Name)
                      .IsUnique();
            });

            modelBuilder.Entity<Brand>(entity =>
            {
                entity.HasIndex(b => b.Name)
                      .IsUnique();
            });

            modelBuilder.Entity<VehicleType>(entity =>
            {
                entity.HasIndex(vt => vt.Name)
                      .IsUnique();
            });

            modelBuilder.Entity<FuelType>(entity =>
            {
                entity.HasIndex(ft => ft.Name)
                      .IsUnique();

                entity.Property(ft => ft.Price)
                      .HasColumnType("decimal(18,2)");
            });

            SeedInitialData(modelBuilder);
        }

        private void SeedInitialData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Profession>().HasData(
                new Profession { Id = 1, Name = "Водитель автобуса" },
                new Profession { Id = 2, Name = "Старший водитель" }
            );

            modelBuilder.Entity<VehicleType>().HasData(
                new VehicleType { Id = 1, Name = "Городской автобус" },
                new VehicleType { Id = 2, Name = "Пригородный автобус" }
            );

            modelBuilder.Entity<Brand>().HasData(
                new Brand { Id = 1, Name = "ПАЗ" },
                new Brand { Id = 2, Name = "ЛиАЗ" },
                new Brand { Id = 3, Name = "МАЗ" }
            );

            modelBuilder.Entity<FuelType>().HasData(
                new FuelType { Id = 1, Name = "Дизель", Price = 55.20m },
                new FuelType { Id = 2, Name = "Газ", Price = 32.50m }
            );
        }
    }
}