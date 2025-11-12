using ConcertBooking.Reposerties.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;


namespace ConcertBooking.Reposerties.Implements
{
    public class UtilityRepo : IUtilityRepo
    {

        private IWebHostEnvironment _env;
        private IHttpContextAccessor _contextAccessor;
        public UtilityRepo(IWebHostEnvironment env, IHttpContextAccessor contextAccessor)
        {
            _env = env;
            _contextAccessor = contextAccessor;
        }

        public Task DeleteFile(string containerName, string dbPath)
        {
            if (dbPath is not null)
            {

                string fileName = Path.GetFileName(dbPath);
                string completePath = Path.Combine(_env.WebRootPath, containerName, fileName);
                if (Directory.Exists(completePath))
                {
                    Directory.Delete(completePath);
                }
            }
            return Task.CompletedTask;
        }

        public async Task<string> EditImage(string containerName, IFormFile file, string dbPath)
        {
            await DeleteFile(containerName, dbPath);
            return await SaveImage(containerName, file);
        }

        public async Task<string> SaveImage(string containerName, IFormFile file)
        {
            try
            {
                string extension = Path.GetExtension(file.FileName);
                string fileName = $"{Guid.NewGuid()}{extension}";
                string folder = Path.Combine(_env.WebRootPath, containerName);
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string filePath = Path.Combine(folder, fileName);

                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    var content = memoryStream.ToArray();
                    await File.WriteAllBytesAsync(containerName, content);
                    await File.WriteAllBytesAsync(filePath, content);
                }

                var basePath = $"{_contextAccessor.HttpContext?.Request.Scheme}://{_contextAccessor.HttpContext?.Request.Host}";
                var completePath = Path.Combine(basePath, containerName, fileName).Replace("\\", "/");

                return completePath;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }
    }
}
