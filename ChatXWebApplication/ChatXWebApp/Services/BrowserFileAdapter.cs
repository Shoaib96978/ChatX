using Core_Layer.InterfaceRepositories.Cloudinary;
using Microsoft.AspNetCore.Components.Forms;

namespace ChatXWebApp.Services
{
    public class BrowserFileAdapter : IUploadableFile
    {
        private readonly IBrowserFile _file;
        private readonly long _maxSize;

        public BrowserFileAdapter(IBrowserFile file, long maxSize = 10 * 1024 * 1024)
        {
            _file = file;
            _maxSize = maxSize;
        }

        public string FileName => _file.Name;
        public long Length => _file.Size;
        public Stream OpenReadStream() => _file.OpenReadStream(_maxSize);
    }
}
