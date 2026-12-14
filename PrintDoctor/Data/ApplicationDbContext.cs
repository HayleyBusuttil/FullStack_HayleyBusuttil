using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrintDoctor.Models.Domain;

namespace PrintDoctor.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<PrintCheck> PrintChecks { get; set; }
        public DbSet<Printer> Printers { get; set; }
    }
}