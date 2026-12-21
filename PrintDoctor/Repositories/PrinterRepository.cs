using PrintDoctor.Data;
using PrintDoctor.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace PrintDoctor.Repositories
{
    public class PrinterRepository : IPrinterRepository
    {
        private ApplicationDbContext db;

        public PrinterRepository(ApplicationDbContext db)
        {
            this.db = db;
        }

        public Printer Add(Printer printer)
        {
            db.Printers.Add(printer);
            db.SaveChanges();
            return printer;
        }

        // Only this user's printers, sorted by name
        public IEnumerable<Printer> GetAllForUser(string userId)
        {
            return db.Printers
                .Include(p => p.PrintChecks)
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.Name)
                .ToList();
        }

        // Ownership check: null if the printer isn't this user's
        public Printer? GetForUser(Guid id, string userId)
        {
            return db.Printers.FirstOrDefault(p => p.Id == id && p.UserId == userId);
        }

        // Only updates if the printer belongs to this user; null otherwise
        public Printer? Update(Printer printer, string userId)
        {
            var existing = GetForUser(printer.Id, userId);
            if (existing == null)
                return null;

            existing.Name = printer.Name;
            existing.Model = printer.Model;
            existing.NozzleSize = printer.NozzleSize;
            db.SaveChanges();
            return existing;
        }

        // Only deletes if the printer belongs to this user; null otherwise
        public Printer? Delete(Guid id, string userId)
        {
            var existing = db.Printers
                .Include(p => p.PrintChecks)
                .FirstOrDefault(p => p.Id == id && p.UserId == userId);
            if (existing == null)
                return null;

            // Keep the user's history: checks that used this printer just lose the link
            foreach (var check in existing.PrintChecks)
                check.PrinterId = null;

            db.Printers.Remove(existing);
            db.SaveChanges();
            return existing;
        }
    }
}