using System.Collections.Generic;
using System.Linq;
using bus_park.Models;
using System.Windows.Forms;
using bus_park.Context;
using Microsoft.EntityFrameworkCore;

namespace bus_park.Services
{
    public class DriverService
    {
        private readonly busparkContext _context;

        public DriverService(busparkContext context)
        {
            _context = context;
        }

        public List<Driver> GetAllDrivers()
        {
            return _context.Drivers
                .Include(d => d.Profession)
                .Include(d => d.Bus)
                .ToList();
        }

        public Driver GetDriverById(int id)
        {
            return _context.Drivers
                .Include(d => d.Profession)
                .Include(d => d.Bus)
                .FirstOrDefault(d => d.Id == id);
        }

        public Driver GetDriverByLicense(string licenseNumber)
        {
            return _context.Drivers
                .FirstOrDefault(d => d.LicenseNumber == licenseNumber);
        }

        public List<Driver> GetDriversWithoutBus()
        {
            return _context.Drivers
                .Where(d => d.BusId == 0)
                .ToList();
        }

        public void AddDriver(Driver driver)
        {
            _context.Drivers.Add(driver);
            _context.SaveChanges();
        }

        public void UpdateDriver(Driver driver)
        {
            _context.Entry(driver).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteDriver(int id)
        {
            var driver = _context.Drivers.Find(id);
            if (driver != null)
            {
                _context.Drivers.Remove(driver);
                _context.SaveChanges();
            }
        }

        public void AssignDriverToBus(int driverId, int busId)
        {
            var driver = _context.Drivers.Find(driverId);
            if (driver != null)
            {
                driver.BusId = busId;
                _context.SaveChanges();
            }
        }
    }
}