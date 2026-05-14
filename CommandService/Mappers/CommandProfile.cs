using AutoMapper;
using CommandService.Dtos;
using CommandService.Models;

namespace CommandService.Mappers
{
    public class CommandProfile:Profile
    {
        public CommandProfile()
        {
            
            CreateMap<Command, CommandReadDto>();
            CreateMap<CommandCreateDto, Command>();
            CreateMap<Platform, PlatformReadDto>();
            CreateMap<PlatformPublishedDto, Platform>()
                .ForMember(x=>x.ExternalId, opt=>opt.MapFrom(src=>src.Id));
        }
    }
}
