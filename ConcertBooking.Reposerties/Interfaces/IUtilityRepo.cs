using Microsoft.AspNetCore.Http;

namespace ConcertBooking.Reposerties.Interfaces
{
    public interface IUtilityRepo
    {
        public Task<string> SaveImage(string containerName, IFormFile file);
        public Task<string> EditImage(string containerName, IFormFile file, string dbPath);
        public Task DeleteFile(string containerName, string dbPath);
    }
}
