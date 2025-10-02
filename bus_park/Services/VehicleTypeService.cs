using System.Collections.Generic;
using System.Linq;
using bus_park.Models;
using System.Windows.Forms;
using bus_park.Context;
using Microsoft.EntityFrameworkCore;

namespace bus_park.Services
{
    public class VehicleTypeService
    {
        private readonly busparkContext _context;

        public VehicleTypeService(busparkContext context)
        {
            _context = context;
        }

        public List<VehicleType> GetAllVehicleTypes()
        {
            return _context.VehicleTypes.ToList();
        }

        public VehicleType GetVehicleTypeById(int id)
        {
            return _context.VehicleTypes.Find(id);
        }

        public void AddVehicleType(VehicleType vehicleType)
        {
            _context.VehicleTypes.Add(vehicleType);
            _context.SaveChanges();
        }

        public void UpdateVehicleType(VehicleType vehicleType)
        {
            _context.Entry(vehicleType).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteVehicleType(int id)
        {
            var vehicleType = _context.VehicleTypes.Find(id);
            if (vehicleType != null)
            {
                _context.VehicleTypes.Remove(vehicleType);
                _context.SaveChanges();
            }
        }
    }
}