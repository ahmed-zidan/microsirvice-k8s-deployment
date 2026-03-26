using Microsoft.EntityFrameworkCore;
using PlatformService.Api.Models;

namespace PlatformService.Api.Data
{
    public class PlatformRepo : IPlatformRepo
    {
        private readonly AppDbContext _appDbContext;
        public PlatformRepo(AppDbContext appDbContext) {
            _appDbContext = appDbContext;
        }
        public void CreatePlatform(Platform platform)
        {
            _appDbContext.Platforms.Add(platform);
        }

        public async Task<IEnumerable<Platform>> GetAllPlatformsAsync()
        {
            return await _appDbContext.Platforms.ToListAsync();
        }

        public async Task<Platform> GetPlatformById(int id)
        {
            return await _appDbContext.Platforms.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> SaveChanges()
        {
            return await _appDbContext.SaveChangesAsync() > 0;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _appDbContext.SaveChangesAsync()) >= 0;
        }
    }
}
