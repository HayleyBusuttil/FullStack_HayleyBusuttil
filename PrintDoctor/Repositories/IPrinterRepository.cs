using PrintDoctor.Models.Domain;

namespace PrintDoctor.Repositories
{
    public interface IPrinterRepository
    {
        Printer Add(Printer printer);
        IEnumerable<Printer> GetAllForUser(string userId);
        Printer? GetForUser(Guid id, string userId);
        Printer? Update(Printer printer, string userId);
        Printer? Delete(Guid id, string userId);
    }
}