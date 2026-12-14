using PrintDoctor.Models.Domain;

namespace PrintDoctor.Repositories
{
    public interface IPrintCheckRepository
    {
        PrintCheck Add(PrintCheck check);
        IEnumerable<PrintCheck> GetAllForUser(string userId);
        PrintCheck? GetForUser(Guid id, string userId);
    }
}