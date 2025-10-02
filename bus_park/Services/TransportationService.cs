using System;
using System.Collections.Generic;
using System.Linq;
using bus_park.Models;
using System.Windows.Forms;
using bus_park.Context;
using Microsoft.EntityFrameworkCore;

namespace bus_park.Services
{
    public class TransportationService
    {
        private readonly busparkContext _context;

        public TransportationService(busparkContext context)
        {
            _context = context;
        }

        public List<Transportation> GetAllTransportations()
        {
            return _context.Transportations
                .Include(t => t.Bus)
                .Include(t => t.Route)
                .ToList();
        }

        public Transportation GetTransportationById(int id)
        {
            return _context.Transportations
                .Include(t => t.Bus)
                .Include(t => t.Route)
                .FirstOrDefault(t => t.Id == id);
        }

        public List<Transportation> GetTransportationsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _context.Transportations
                .Where(t => t.Date >= startDate && t.Date <= endDate)
                .OrderBy(t => t.Date)
                .ToList();
        }

        public void AddTransportation(Transportation transportation)
        {
            _context.Transportations.Add(transportation);
            _context.SaveChanges();
        }

        public void UpdateTransportation(Transportation transportation)
        {
            _context.Entry(transportation).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteTransportation(int id)
        {
            var transportation = _context.Transportations.Find(id);
            if (transportation != null)
            {
                _context.Transportations.Remove(transportation);
                _context.SaveChanges();
            }
        }
    }
}