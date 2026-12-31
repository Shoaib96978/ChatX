using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core_Layer.InterfaceRepositories.Cloudinary
{
    public interface ICloudStorageService
    {
        Task<CloudinaryUploadResult> UploadImageAsync(IUploadableFile file, string folder, CancellationToken ct = default);
    }
}
