using AutoMapper;
using CommandService.Data;
using CommandService.Dtos;
using CommandService.Models;
using Microsoft.AspNetCore.Mvc;

namespace CommandService.Controllers
{
    [ApiController]
    [Route("api/c/platforms/{platformId}/commands")]
    public class PlatformsController : ControllerBase
    {
        private readonly ICommandRepo _repository;
        private readonly IMapper _mapper;
        public PlatformsController(ICommandRepo commandRepo, IMapper mapper)
        {
            _repository = commandRepo;
            _mapper = mapper;
        }
       
        [HttpPost("TestInboundConnection")]
        public ActionResult TestInboundConnection()
        {
            Console.WriteLine("--> Inbound POST # Command Service");
            return Ok("Inbound test of from Platforms Controller");
        }

        [HttpGet("platforms")]
        public ActionResult GetPlatforms()
        {
            
            Console.WriteLine("--> Getting Platforms from Command Service");
            var platformItems = _repository.GetAllPlatforms();
            return Ok(_mapper.Map<IEnumerable<PlatformReadDto>>(platformItems));
        
        }

        [HttpGet("commands")]
        public ActionResult GetPlatforms(int platformId)
        {
             Console.WriteLine("--> Getting Platforms from Command Service");
            var platformItems = _repository.GetCommandsForPlatform(platformId);
            return Ok(_mapper.Map<IEnumerable<PlatformReadDto>>(platformItems));
        }

        [HttpPost("commands")]
        public ActionResult CreateCommand(int platformId, CommandCreateDto commandCreateDto)
        {
            Console.WriteLine("--> Creating Command");

            var commandModel = _mapper.Map<Command>(commandCreateDto);
            _repository.CreateCommand(platformId,commandModel);
            _repository.SaveChanges();
            var commandReadDto = _mapper.Map<CommandReadDto>(commandModel);
            return Ok();
        }
        
        [HttpGet("commands/{commandId}")]
        public ActionResult<IEnumerable<string>> GetCommands(int commandId , int platformId)
        {
            Console.WriteLine("--> Getting Commands from Command Service");
            var command = _repository.GetCommand(platformId,commandId);
            return Ok(_mapper.Map<CommandReadDto>(command));
        }


    }
}
