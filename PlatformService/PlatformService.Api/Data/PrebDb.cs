using Microsoft.EntityFrameworkCore;
using PlatformService.Api.Models;

namespace PlatformService.Api.Data
{
    public static class PrebDb
    {
        public static void PrebPopulate(IApplicationBuilder applicationBuilder , bool isProd) {

            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var AppDbContext = serviceScope.ServiceProvider.GetRequiredService<AppDbContext>();
                
                SeedData(AppDbContext, isProd);
            
            }
        }

        private static void SeedData(AppDbContext appDbContext, bool isProd) {

            if (isProd)
            {
                Console.WriteLine("--> Attempting to apply migrations...");
                try
                {
                    appDbContext.Database.Migrate();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"--> Could not run migrations: {ex.Message}");
                }
            }


            if (appDbContext.Platforms.Any()) return;
            
            appDbContext.Platforms.AddRange(new Platform() { Name = "Dotnet", Publisher = "Microsoft", Cost = "Free" });
            appDbContext.Platforms.AddRange(new Platform() { Name = "SQL Server Express", Publisher = "Microsoft", Cost = "Free" });
            appDbContext.Platforms.AddRange(new Platform() { Name = "Kubernetes", Publisher = "Cloud Native Computing Foundation", Cost = "Free" });
            appDbContext.SaveChanges();

        }

    }
}
