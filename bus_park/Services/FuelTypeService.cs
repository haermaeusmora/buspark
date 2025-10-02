using System.Collections.Generic;
using System.Linq;
using bus_park.Models;
using System.Windows.Forms;
using bus_park.Context;
using Microsoft.EntityFrameworkCore;

namespace bus_park.Services
{
    public class FuelTypeService
    {
        private readonly busparkContext _context;

        public FuelTypeService(busparkContext context)
        {
            _context = context;
        }

        public List<FuelType> GetAllFuelTypes()
        {
            return _context.FuelTypes.ToList();
        }

        public FuelType GetFuelTypeById(int id)
        {
            return _context.FuelTypes.Find(id);
        }

        public void AddFuelType(FuelType fuelType)
        {
            _context.FuelTypes.Add(fuelType);
            _context.SaveChanges();
        }

        public void UpdateFuelType(FuelType fuelType)
        {
            _context.Entry(fuelType).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteFuelType(int id)
        {
            var fuelType = _context.FuelTypes.Find(id);
            if (fuelType != null)
            {
                _context.FuelTypes.Remove(fuelType);
                _context.SaveChanges();
            }
        }
    }
}