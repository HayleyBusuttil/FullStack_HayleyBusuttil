using PrintDoctor.Data;
using PrintDoctor.Models.Domain;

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
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.Name)
                .ToList();
        }

        // Ownership check: null if the printer isn't this user's
        public Printer? GetForUser(Guid id, string userId)
        {
            return db.Printers.FirstOrDefault(p => p.Id == id && p.UserId == userId);
        }
    }
}