using AutoMapper;
using PlatformService.Api.Dtos;
using PlatformService.Api.Models;

namespace PlatformService.Api.Profiles
{
    public class AppProfile:Profile
    {
        public AppProfile()
        {
            CreateMap<Platform, PlatformReadDto>();
            CreateMap<PlatformCreateDto, Platform>();
           CreateMap<PlatformReadDto, PlatformPublishedDto>();
        }
    }
}
