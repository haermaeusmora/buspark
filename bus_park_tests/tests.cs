using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EntityFrameworkCore;
using bus_park.Context;
using bus_park.Models;
using bus_park.Services;
using System.Linq;
using System.Collections.Generic;

namespace bus_park.Tests
{
    [TestClass]
    public class BusServiceTests
    {
        private busparkContext _context;
        private BusService _service;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<busparkContext>()
                .UseInMemoryDatabase(databaseName: "TestBusDb")
                .Options;
            _context = new busparkContext(options);

            var brand = new Brand { Id = 1, Name = "TestBrand" };
            var type = new VehicleType { Id = 1, Name = "TestType" };
            var fuel = new FuelType { Id = 1, Name = "TestFuel", Price = 50.0m };
            _context.Brands.Add(brand);
            _context.VehicleTypes.Add(type);
            _context.FuelTypes.Add(fuel);
            _context.SaveChanges();

            _service = new BusService(_context);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (_context != null)
            {
                _context.Database.EnsureDeleted();
                _context.Dispose();
            }
        }

        [TestMethod]
        public void AddBus_AddsBusToDatabase()
        {
            var bus = new Bus
            {
                LicensePlate = "A123BC",
                Model = "ModelX",
                BrandId = 1,
                VehicleTypeId = 1,
                FuelTypeId = 1,
                Status = BusStatus.InPark
            };
            _service.AddBus(bus);

            Assert.AreEqual(1, _context.Buses.Count());
            Assert.AreEqual("A123BC", _context.Buses.First().LicensePlate);
        }

        [TestMethod]
        public void GetAllBuses_ReturnsOnlyNotDeleted()
        {
            var bus1 = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            var bus2 = new Bus { LicensePlate = "A2", Model = "M2", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.OnRoute, IsDeleted = true };
            _context.Buses.AddRange(bus1, bus2);
            _context.SaveChanges();

            var result = _service.GetAllBuses();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("A1", result[0].LicensePlate);
        }

        [TestMethod]
        public void GetAllBuses_WithIncludeDeleted_ReturnsAll()
        {
            var bus1 = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            var bus2 = new Bus { LicensePlate = "A2", Model = "M2", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.OnRoute, IsDeleted = true };
            _context.Buses.AddRange(bus1, bus2);
            _context.SaveChanges();

            var result = _service.GetAllBuses(true);

            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void GetBusById_ReturnsCorrectBus()
        {
            var bus = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            _context.Buses.Add(bus);
            _context.SaveChanges();

            var found = _service.GetBusById(bus.Id);

            Assert.IsNotNull(found);
            Assert.AreEqual("A1", found.LicensePlate);
        }

        [TestMethod]
        public void GetBusByLicensePlate_ReturnsCorrectBus()
        {
            var bus = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            _context.Buses.Add(bus);
            _context.SaveChanges();

            var found = _service.GetBusByLicensePlate("A1");

            Assert.IsNotNull(found);
            Assert.AreEqual("A1", found.LicensePlate);
        }

        [TestMethod]
        public void UpdateBus_UpdatesBus()
        {
            var bus = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            _context.Buses.Add(bus);
            _context.SaveChanges();

            bus.Model = "UpdatedModel";
            _service.UpdateBus(bus);

            var updated = _context.Buses.Find(bus.Id);
            Assert.AreEqual("UpdatedModel", updated.Model);
        }

        [TestMethod]
        public void SoftDeleteBus_SetsIsDeleted()
        {
            var bus = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            _context.Buses.Add(bus);
            _context.SaveChanges();

            _service.SoftDeleteBus(bus.Id);

            var deleted = _context.Buses.Find(bus.Id);
            Assert.IsTrue(deleted.IsDeleted);
        }

        [TestMethod]
        public void HardDeleteBus_RemovesBus()
        {
            var bus = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            _context.Buses.Add(bus);
            _context.SaveChanges();

            _service.HardDeleteBus(bus.Id);

            Assert.AreEqual(0, _context.Buses.Count());
        }

        [TestMethod]
        public void CleanupDeletedBuses_RemovesOnlyDeleted()
        {
            var bus1 = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            var bus2 = new Bus { LicensePlate = "A2", Model = "M2", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.OnRoute, IsDeleted = true };
            _context.Buses.AddRange(bus1, bus2);
            _context.SaveChanges();

            _service.CleanupDeletedBuses();

            Assert.AreEqual(1, _context.Buses.Count());
            Assert.AreEqual("A1", _context.Buses.First().LicensePlate);
        }

        [TestMethod]
        public void GetBusesOnRouteCount_ReturnsCorrectCount()
        {
            var bus1 = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.OnRoute };
            var bus2 = new Bus { LicensePlate = "A2", Model = "M2", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            _context.Buses.AddRange(bus1, bus2);
            _context.SaveChanges();

            var count = _service.GetBusesOnRouteCount();

            Assert.AreEqual(1, count);
        }

        [TestMethod]
        public void GetBusesByStatus_ReturnsCorrectBuses()
        {
            var bus1 = new Bus { LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.OnRoute };
            var bus2 = new Bus { LicensePlate = "A2", Model = "M2", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            _context.Buses.AddRange(bus1, bus2);
            _context.SaveChanges();

            var result = _service.GetBusesByStatus(BusStatus.OnRoute);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("A1", result[0].LicensePlate);
        }
    }

    [TestClass]
    public class DriverServiceTests
    {
        private busparkContext _context;
        private DriverService _service;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<busparkContext>()
                .UseInMemoryDatabase(databaseName: "TestDriverDb")
                .Options;
            _context = new busparkContext(options);

            var prof = new Profession { Id = 1, Name = "Водитель автобуса" };
            var bus = new Bus { Id = 1, LicensePlate = "A1", Model = "M1", BrandId = 1, VehicleTypeId = 1, FuelTypeId = 1, Status = BusStatus.InPark };
            var brand = new Brand { Id = 1, Name = "TestBrand" };
            var type = new VehicleType { Id = 1, Name = "TestType" };
            var fuel = new FuelType { Id = 1, Name = "TestFuel", Price = 50.0m };
            _context.Professions.Add(prof);
            _context.Brands.Add(brand);
            _context.VehicleTypes.Add(type);
            _context.FuelTypes.Add(fuel);
            _context.Buses.Add(bus);
            _context.SaveChanges();

            _service = new DriverService(_context);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (_context != null)
            {
                _context.Database.EnsureDeleted();
                _context.Dispose();
            }
        }

        [TestMethod]
        public void AddDriver_AddsDriverToDatabase()
        {
            var driver = new Driver
            {
                LastName = "Ivanov",
                FirstName = "Ivan",
                MiddleName = "Ivanovich",
                ProfessionId = 1,
                BusId = 1,
                LicenseNumber = "12345"
            };
            _service.AddDriver(driver);

            Assert.AreEqual(1, _context.Drivers.Count());
            Assert.AreEqual("Ivanov", _context.Drivers.First().LastName);
        }

        [TestMethod]
        public void GetAllDrivers_ReturnsAllDrivers()
        {
            var driver = new Driver
            {
                LastName = "Ivanov",
                FirstName = "Ivan",
                MiddleName = "Ivanovich",
                ProfessionId = 1,
                BusId = 1,
                LicenseNumber = "12345"
            };
            _context.Drivers.Add(driver);
            _context.SaveChanges();

            var result = _service.GetAllDrivers();

            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void GetDriverById_ReturnsCorrectDriver()
        {
            var driver = new Driver
            {
                LastName = "Ivanov",
                FirstName = "Ivan",
                MiddleName = "Ivanovich",
                ProfessionId = 1,
                BusId = 1,
                LicenseNumber = "12345"
            };
            _context.Drivers.Add(driver);
            _context.SaveChanges();

            var found = _service.GetDriverById(driver.Id);

            Assert.IsNotNull(found);
            Assert.AreEqual("Ivanov", found.LastName);
        }

        [TestMethod]
        public void GetDriverByLicense_ReturnsCorrectDriver()
        {
            var driver = new Driver
            {
                LastName = "Ivanov",
                FirstName = "Ivan",
                MiddleName = "Ivanovich",
                ProfessionId = 1,
                BusId = 1,
                LicenseNumber = "12345"
            };
            _context.Drivers.Add(driver);
            _context.SaveChanges();

            var found = _service.GetDriverByLicense("12345");

            Assert.IsNotNull(found);
            Assert.AreEqual("Ivanov", found.LastName);
        }

        [TestMethod]
        public void GetDriversWithoutBus_ReturnsCorrectDrivers()
        {
            var driver1 = new Driver
            {
                LastName = "Ivanov",
                FirstName = "Ivan",
                MiddleName = "Ivanovich",
                ProfessionId = 1,
                BusId = 0,
                LicenseNumber = "12345"
            };
            var driver2 = new Driver
            {
                LastName = "Petrov",
                FirstName = "Petr",
                MiddleName = "Petrovich",
                ProfessionId = 1,
                BusId = 1,
                LicenseNumber = "54321"
            };
            _context.Drivers.AddRange(driver1, driver2);
            _context.SaveChanges();

            var result = _service.GetDriversWithoutBus();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Ivanov", result[0].LastName);
        }

        [TestMethod]
        public void UpdateDriver_UpdatesDriver()
        {
            var driver = new Driver
            {
                LastName = "Ivanov",
                FirstName = "Ivan",
                MiddleName = "Ivanovich",
                ProfessionId = 1,
                BusId = 1,
                LicenseNumber = "12345"
            };
            _context.Drivers.Add(driver);
            _context.SaveChanges();

            driver.LastName = "Updated";
            _service.UpdateDriver(driver);

            var updated = _context.Drivers.Find(driver.Id);
            Assert.AreEqual("Updated", updated.LastName);
        }

        [TestMethod]
        public void DeleteDriver_RemovesDriver()
        {
            var driver = new Driver
            {
                LastName = "Ivanov",
                FirstName = "Ivan",
                MiddleName = "Ivanovich",
                ProfessionId = 1,
                BusId = 1,
                LicenseNumber = "12345"
            };
            _context.Drivers.Add(driver);
            _context.SaveChanges();

            _service.DeleteDriver(driver.Id);

            Assert.AreEqual(0, _context.Drivers.Count());
        }

        [TestMethod]
        public void AssignDriverToBus_UpdatesBusId()
        {
            var driver = new Driver
            {
                LastName = "Ivanov",
                FirstName = "Ivan",
                MiddleName = "Ivanovich",
                ProfessionId = 1,
                BusId = 0,
                LicenseNumber = "12345"
            };
            _context.Drivers.Add(driver);
            _context.SaveChanges();

            _service.AssignDriverToBus(driver.Id, 1);

            var updated = _context.Drivers.Find(driver.Id);
            Assert.AreEqual(1, updated.BusId);
        }
    }
}
