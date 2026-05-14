using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PlatformService.Api.AsyncDataServices;
using PlatformService.Api.Data;
using PlatformService.Api.Dtos;
using PlatformService.Api.Models;
using PlatformService.Api.SyncDataServics.Http;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PlatformService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlatformController : ControllerBase
    {
        private readonly IPlatformRepo _platformRepo;
        private readonly IMapper _mapper;
        private readonly ICommandDataClient _commandDataClient;
        private readonly IMessageBusClient _messageBusClient;
        public PlatformController( IPlatformRepo platformRepo,
            IMapper mapper ,
            IMessageBusClient messageBusClient
            , ICommandDataClient commandDataClient) {
            _platformRepo = platformRepo;
            _messageBusClient = messageBusClient;
            _mapper = mapper;
            _commandDataClient = commandDataClient;
        }

        // GET: api/<PlatformController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var platforms = await _platformRepo.GetAllPlatformsAsync();
            var platformReadDtos = _mapper.Map<IEnumerable<PlatformReadDto>>(platforms);
                return Ok(platformReadDtos);
        }

        // GET api/<PlatformController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var platform = await _platformRepo.GetPlatformById(id);
            var platformReadDto = _mapper.Map<PlatformReadDto>(platform);
            return Ok(platformReadDto);
        }

        // POST api/<PlatformController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PlatformCreateDto dto)
        {
            var platform = _mapper.Map<Platform>(dto);
            _platformRepo.CreatePlatform(platform);
           var x = await _platformRepo.SaveChanges();

            var platformReadDto = _mapper.Map<PlatformReadDto>(platform);
            
            //send sync message
            try
            {
                await _commandDataClient.SendPlatformToCommand(platformReadDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Could not send synchronously: {ex.Message}");
            }

            //send async message
            try
            {
                var platformPublishedDto = _mapper.Map<PlatformPublishedDto>(platformReadDto);
                platformPublishedDto.Event = "Platform_Published";
                await _messageBusClient.PublishNewPlatform(platformPublishedDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Could not send asynchronously: {ex.Message}");
            }
            return Ok();
        }

        // PUT api/<PlatformController>/5
       /* [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] PlatformCreateDto dto)
        {
            var platform = _mapper.Map<Platform>(dto);
            _platformRepo.upda(platform);
            await _platformRepo.SaveChanges();
            return Ok();
        }
*/
        // DELETE api/<PlatformController>/5
       /* [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
        }*/
    }
}
