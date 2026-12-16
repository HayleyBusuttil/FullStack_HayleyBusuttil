using PrintDoctor.Models.Domain;

namespace PrintDoctor.Repositories
{
    public interface IPrinterRepository
    {
        Printer Add(Printer printer);
        IEnumerable<Printer> GetAllForUser(string userId);
        Printer? GetForUser(Guid id, string userId);
    }
}