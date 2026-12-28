using Application.Interface.Services.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.Common
{
    public class LocalFileStorage 
    {
        private readonly string _webRoot;
        public LocalFileStorage(string webRoot) => _webRoot = Path.GetFullPath(webRoot);

        public void Delete(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            var fullPath = Path.GetFullPath(Path.Combine(_webRoot, relativePath.TrimStart('/')));
            var uploads = Path.Combine(_webRoot, "uploads") + Path.DirectorySeparatorChar;

            if (fullPath.StartsWith(uploads, StringComparison.Ordinal) && File.Exists(fullPath))
                File.Delete(fullPath);
        }

        public async Task<string> SaveAsync(Stream content, string folder, string extension, CancellationToken ct = default)
        {
            var directory = Path.Combine(_webRoot, "uploads", folder);
            Directory.CreateDirectory(directory);

            var fileName = $"{Guid.NewGuid():N}{extension}"; 
            var fullPath = Path.Combine(directory, fileName);

            try
            {
                await using var file = new FileStream(fullPath, FileMode.CreateNew);
                await content.CopyToAsync(file, ct);
            }
            catch
            {
                File.Delete(fullPath);
                throw;
            }

            return $"/uploads/{folder}/{fileName}";
        }
    }
}
