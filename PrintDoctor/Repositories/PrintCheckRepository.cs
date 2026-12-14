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

        public IEnumerable<PrintCheck> GetAllForUser(string userId)
        {
            return db.PrintChecks
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();
        }

        public PrintCheck? GetForUser(Guid id, string userId)
        {
            // Ownership check happens here, on the server
            return db.PrintChecks.FirstOrDefault(c => c.Id == id && c.UserId == userId);
        }
    }
}