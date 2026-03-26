using PlatformService.Api.Models;

namespace PlatformService.Api.Data
{
    public interface IPlatformRepo
    {
        Task<bool> SaveChanges();

        Task<IEnumerable<Platform>> GetAllPlatformsAsync();
        Task<Platform> GetPlatformById(int id);
        void CreatePlatform(Platform platform);
    }
}
