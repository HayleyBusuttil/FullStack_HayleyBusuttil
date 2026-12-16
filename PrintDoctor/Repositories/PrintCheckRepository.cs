using Microsoft.EntityFrameworkCore;
using PrintDoctor.Data;
using PrintDoctor.Models.Domain;

namespace PrintDoctor.Repositories
{
    public class PrintCheckRepository : IPrintCheckRepository
    {
        private ApplicationDbContext db;

        public PrintCheckRepository(ApplicationDbContext db)
        {
            this.db = db;
        }

        public PrintCheck Add(PrintCheck check)
        {
            db.PrintChecks.Add(check);
            db.SaveChanges();
            return check;
        }

        // Only this user's checks, newest first, with their printer loaded
        public IEnumerable<PrintCheck> GetAllForUser(string userId)
        {
            return db.PrintChecks
                .Include(c => c.Printer)
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
        }

        // Ownership check: returns the record only if this user owns it, otherwise null
        public PrintCheck? GetForUser(Guid id, string userId)
        {
            return db.PrintChecks
                .Include(c => c.Printer)
                .FirstOrDefault(c => c.Id == id && c.UserId == userId);
        }
    }
}