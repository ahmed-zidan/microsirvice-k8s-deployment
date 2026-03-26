using PlatformService.Api.Dtos;

namespace PlatformService.Api.SyncDataServics.Http
{
    public interface ICommandDataClient
    {
        Task SendPlatformToCommand(PlatformReadDto platformReadDto);
    }
}
