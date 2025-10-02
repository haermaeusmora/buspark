using System.Collections.Generic;
using System.Linq;
using bus_park.Models;
using System.Windows.Forms;
using bus_park.Context;
using Microsoft.EntityFrameworkCore;

namespace bus_park.Services
{
    public class ProfessionService
    {
        private readonly busparkContext _context;

        public ProfessionService(busparkContext context)
        {
            _context = context;
        }

        public List<Profession> GetAllProfessions()
        {
            return _context.Professions.ToList();
        }

        public Profession GetProfessionById(int id)
        {
            return _context.Professions.Find(id);
        }

        public void AddProfession(Profession profession)
        {
            _context.Professions.Add(profession);
            _context.SaveChanges();
        }

        public void UpdateProfession(Profession profession)
        {
            _context.Entry(profession).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteProfession(int id)
        {
            var profession = _context.Professions.Find(id);
            if (profession != null)
            {
                _context.Professions.Remove(profession);
                _context.SaveChanges();
            }
        }
    }
}