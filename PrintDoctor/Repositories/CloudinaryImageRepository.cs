using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace PrintDoctor.Repositories
{
    public class CloudinaryImageRepository : IImageRepository
    {
        IConfiguration configuration;
        Account account;

        public CloudinaryImageRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
            account = new Account(
                configuration.GetSection("Cloudinary")["CloudName"],
                configuration.GetSection("Cloudinary")["ApiKey"],
                configuration.GetSection("Cloudinary")["ApiSecret"]);
        }

        public UploadedImage? Upload(IFormFile file)   // <- was string?
        {
            try
            {
                var client = new Cloudinary(account);
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, file.OpenReadStream()),
                    DisplayName = file.FileName
                };
                var uploadResult = client.Upload(uploadParams);
                if (uploadResult != null && uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                    return new UploadedImage(uploadResult.PublicId, uploadResult.SecureUrl.ToString());
                return null;
            }
            catch (Exception)
            {
                // Cloudinary unreachable / bad credentials -> controller returns 503
                return null;
            }
        }
    }
}