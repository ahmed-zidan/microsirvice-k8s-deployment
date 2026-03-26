using PlatformService.Api.Models;

namespace PlatformService.Api.Data
{
    public static class PrebDb
    {
        public static void PrebPopulate(IApplicationBuilder applicationBuilder) {

            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var AppDbContext = serviceScope.ServiceProvider.GetRequiredService<AppDbContext>();
                
                SeedData(AppDbContext);
            
            }
        }

        private static void SeedData(AppDbContext appDbContext) { 
            
            if(appDbContext.Platforms.Any()) return;
            
            appDbContext.Platforms.AddRange(new Platform() { Name = "Dotnet", Publisher = "Microsoft", Cost = "Free" });
            appDbContext.Platforms.AddRange(new Platform() { Name = "SQL Server Express", Publisher = "Microsoft", Cost = "Free" });
            appDbContext.Platforms.AddRange(new Platform() { Name = "Kubernetes", Publisher = "Cloud Native Computing Foundation", Cost = "Free" });
            appDbContext.SaveChanges();

        }

    }
}
