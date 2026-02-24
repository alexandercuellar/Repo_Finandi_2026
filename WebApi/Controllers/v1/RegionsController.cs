
using Application.Features.Regions.commandas.CreateRegionCommand;
using Application.Features.Regions.commandas.UpdateRegionCommand;
using Application.Features.Regions.commands.DeleteRegionCommand;
using Application.Features.Regions.commands.SyncRegions;
using Application.Features.Regions.Queries.GetAllRegions;
using Application.Features.Regions.Queries.GetRegionById;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.v1
{
    [ApiVersion("1.0")]
    public class RegionsController : BaseApiController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await Mediator.Send(new GetAllRegionsQuery()));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await Mediator.Send(new GetRegionByIdQuery { Id = id }));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRegionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody] UpdateRegionCommand command,int id)
        {
            if (id != command.Id)
                return BadRequest("El id de la URL no coincide con el del cuerpo");
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            
            return Ok(await Mediator.Send(new DeleteRegionCommand { Id=id}));
        }

        [HttpPost("sync")]
        public async Task<IActionResult> Sync()
        {
            return Ok(await Mediator.Send(new SyncRegionsCommand()));
        }

        [HttpPost("sync/{id}")]
        public async Task<IActionResult> SyncByID(int id)
        {
            return Ok(await Mediator.Send(new SyncRegionsByIdCommand(id)));
        }
    }
}
