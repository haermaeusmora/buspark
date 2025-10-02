using System.Collections.Generic;
using System.Linq;
using bus_park.Models;
using System.Windows.Forms;
using bus_park.Context;
using Microsoft.EntityFrameworkCore;

namespace bus_park.Services
{
    public class BusService
    {
        private readonly busparkContext _context;

        public BusService(busparkContext context)
        {
            _context = context;
        }

        public List<Bus> GetAllBuses(bool includeDeleted = false)
        {
            var query = _context.Buses
                .Include(b => b.Brand)
                .Include(b => b.VehicleType)
                .Include(b => b.FuelType)
                .Include(b => b.Drivers)
                .AsQueryable();

            if (!includeDeleted)
            {
                query = query.Where(b => !b.IsDeleted);
            }

            return query.ToList();
        }

        public Bus GetBusById(int id)
        {
            return _context.Buses
                .Include(b => b.Brand)
                .Include(b => b.VehicleType)
                .Include(b => b.FuelType)
                .Include(b => b.Drivers)
                .FirstOrDefault(b => b.Id == id && !b.IsDeleted);
        }

        public Bus GetBusByLicensePlate(string licensePlate)
        {
            return _context.Buses
                .Include(b => b.Drivers)
                .FirstOrDefault(b => b.LicensePlate == licensePlate && !b.IsDeleted);
        }

        public void AddBus(Bus bus)
        {
            _context.Buses.Add(bus);
            _context.SaveChanges();
        }

        public void UpdateBus(Bus bus)
        {
            _context.Entry(bus).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void SoftDeleteBus(int id)
        {
            var bus = _context.Buses.Find(id);
            if (bus != null)
            {
                bus.IsDeleted = true;
                _context.SaveChanges();
            }
        }

        public void HardDeleteBus(int id)
        {
            var bus = _context.Buses.Find(id);
            if (bus != null)
            {
                _context.Buses.Remove(bus);
                _context.SaveChanges();
            }
        }

        public void CleanupDeletedBuses()
        {
            var deletedBuses = _context.Buses.Where(b => b.IsDeleted).ToList();
            _context.Buses.RemoveRange(deletedBuses);
            _context.SaveChanges();
        }

        public int GetBusesOnRouteCount()
        {
            return _context.Buses.Count(b => b.Status == BusStatus.OnRoute && !b.IsDeleted);
        }

        public List<Bus> GetBusesByStatus(BusStatus status)
        {
            return _context.Buses
                .Where(b => b.Status == status && !b.IsDeleted)
                .ToList();
        }
    }
}