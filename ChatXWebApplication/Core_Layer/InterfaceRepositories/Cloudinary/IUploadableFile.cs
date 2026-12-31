using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core_Layer.InterfaceRepositories.Cloudinary
{
    public interface IUploadableFile
    {
        string FileName { get; }
        long Length { get; }
        Stream OpenReadStream();
    }
}
