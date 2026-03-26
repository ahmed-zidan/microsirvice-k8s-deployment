
using Microsoft.EntityFrameworkCore;
using PlatformService.Api.Data;
using PlatformService.Api.Profiles;
using PlatformService.Api.SyncDataServics.Http;

namespace PlatformService.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("InMem"));
            builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();

            builder.Services.AddAutoMapper(typeof(AppProfile));
            builder.Services.AddHttpClient<ICommandDataClient, HttpCommandDataClient>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            PrebDb.PrebPopulate(app);

            app.Run();
        }
    }
}
