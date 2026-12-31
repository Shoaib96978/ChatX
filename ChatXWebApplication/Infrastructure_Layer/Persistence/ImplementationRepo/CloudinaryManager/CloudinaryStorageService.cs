using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Core_Layer.InterfaceRepositories.Cloudinary;

namespace Infrastructure_Layer.Persistence.ImplementationRepo.CloudinaryManager
{
    // Infrastructure/Services/CloudinaryStorageService.cs
    public class CloudinaryStorageService : ICloudStorageService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryStorageService(Cloudinary cloudinary) => _cloudinary = cloudinary;

        public async Task<CloudinaryUploadResult> UploadImageAsync(IUploadableFile file, string folder, CancellationToken ct = default)
        {
            await using var stream = file.OpenReadStream();

            var result = await _cloudinary.UploadAsync(new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = folder
            }, ct);

            if (result.Error != null)
                throw new InvalidOperationException(result.Error.Message);

            return new CloudinaryUploadResult
            {
                PublicId = result.PublicId,
                SecureUrl = result.SecureUrl?.ToString() ?? "",
                Bytes = result.Bytes
            };
        }
    }
}
