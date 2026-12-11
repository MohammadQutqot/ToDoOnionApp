
using core.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace API.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _environment;

        public LocalFileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        private string GetWebRootPath()
        {
            return _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        }

        private string GetFullPath(string filePath)
        {
            var rootPath = Path.GetFullPath(GetWebRootPath());
            var fullPath = Path.GetFullPath(
                Path.Combine(rootPath, filePath));

            if (!fullPath.StartsWith(
                rootPath + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Invalid file path.");
            }

            return fullPath;
        }

        public async Task<string> SaveFileAsync(
            Stream fileStream,
            string fileName,
            string folderPath)
        {
            var safeFileName = Path.GetFileName(fileName);
            var relativePath = Path.Combine(folderPath, safeFileName);

            var fullPath = GetFullPath(relativePath);
            var directory = Path.GetDirectoryName(fullPath)!;

            Directory.CreateDirectory(directory);

            await using var file = new FileStream(
                fullPath,
                FileMode.Create,
                FileAccess.Write);

            await fileStream.CopyToAsync(file);

            return relativePath.Replace('\\', '/');
        }

        public Task<Stream?> GetFileAsync(string filePath)
        {
            var fullPath = GetFullPath(filePath);

            if (!File.Exists(fullPath))
                return Task.FromResult<Stream?>(null);

            Stream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            return Task.FromResult<Stream?>(stream);
        }

        public Task DeleteFileAsync(string filePath)
        {
            var fullPath = GetFullPath(filePath);

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }
    }
}
