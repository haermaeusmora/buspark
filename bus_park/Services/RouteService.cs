using System.Collections.Generic;
using System.Linq;
using bus_park.Models;
using System.Windows.Forms;
using bus_park.Context;
using Microsoft.EntityFrameworkCore;

namespace bus_park.Services
{
    public class RouteService
    {
        private readonly busparkContext _context;

        public RouteService(busparkContext context)
        {
            _context = context;
        }

        public List<Route> GetAllRoutes()
        {
            return _context.Routes.ToList();
        }

        public Route GetRouteById(int id)
        {
            return _context.Routes.Find(id);
        }

        public Route GetRouteByNumber(string routeNumber)
        {
            return _context.Routes.FirstOrDefault(r => r.RouteNumber == routeNumber);
        }

        public void AddRoute(Route route)
        {
            _context.Routes.Add(route);
            _context.SaveChanges();
        }

        public void UpdateRoute(Route route)
        {
            _context.Entry(route).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteRoute(int id)
        {
            var route = _context.Routes.Find(id);
            if (route != null)
            {
                _context.Routes.Remove(route);
                _context.SaveChanges();
            }
        }

        public List<Transportation> GetRouteTransportations(int routeId)
        {
            return _context.Transportations
                .Include(t => t.Bus)
                .Where(t => t.RouteId == routeId)
                .OrderByDescending(t => t.Date)
                .ToList();
        }
    }
}