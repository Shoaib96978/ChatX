using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core_Layer.InterfaceRepositories.Cloudinary
{
    public class CloudinaryUploadResult
    {
        public string PublicId { get; set; } = "";
        public string SecureUrl { get; set; } = "";
        public long Bytes { get; set; }
    }
}
