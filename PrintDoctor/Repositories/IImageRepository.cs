using System.Net;

namespace PrintDoctor.Repositories
{
    public record UploadedImage(string PublicId, string Url);
    public interface IImageRepository
    {
        UploadedImage? Upload(IFormFile file);
    }
}
