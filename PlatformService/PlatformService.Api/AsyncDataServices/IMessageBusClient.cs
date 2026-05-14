
using PlatformService.Api.Dtos;
namespace PlatformService.Api.AsyncDataServices
{
    public interface IMessageBusClient
    {
        Task PublishNewPlatform(PlatformPublishedDto platformPublishedDto);
    }
}
