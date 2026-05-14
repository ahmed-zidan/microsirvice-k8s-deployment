
using Microsoft.EntityFrameworkCore;
using PlatformService.Api.AsyncDataServices;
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

            var webHostEnvironment = builder.Environment.EnvironmentName;
            if (webHostEnvironment == "Production")
            {
                Console.WriteLine("--> Using SqlServer Db");
                Console.WriteLine(builder.Configuration.GetConnectionString("PlatformConn") + "");
                builder.Services.AddDbContext<AppDbContext>(opt =>
                    opt.UseSqlServer(builder.Configuration.GetConnectionString("PlatformConn")));
            }
            else
            {
                Console.WriteLine("--> Using InMem Db");
                builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("InMem"));
            }
            builder.Services
            .AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("InMem"));
            builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();

            builder.Services.AddAutoMapper(typeof(AppProfile));
            builder.Services.AddHttpClient<ICommandDataClient, HttpCommandDataClient>();
            builder.Services.AddSingleton<IMessageBusClient, MessageBusClient>();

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

            PrebDb.PrebPopulate(app, webHostEnvironment=="Production");

            app.Run();
        }
    }
}
