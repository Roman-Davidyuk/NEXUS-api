using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.SystemRequirements.Commands;
using Domain.Games;
using Domain.SystemRequirements;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("requirements/v1")]
[ApiController]
public class SystemRequirementController(ISender sender, ISystemRequirementQueries requirementQueries) : ControllerBase
{
    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<SystemRequirementDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await requirementQueries.GetById(new SystemRequirementId(id), cancellationToken);
        return entity.Match<ActionResult<SystemRequirementDto>>(
            r => Ok(SystemRequirementDto.FromDomainModel(r)),
            () => NotFound()
        );
    }

    [HttpGet("[action]/game/{gameId:guid}")]
    public async Task<ActionResult<IReadOnlyList<SystemRequirementDto>>> GetByGameId([FromRoute] Guid gameId, CancellationToken cancellationToken)
    {
        var entities = await requirementQueries.GetByGameId(new GameId(gameId), cancellationToken);
        return entities.Select(SystemRequirementDto.FromDomainModel).ToList();
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<SystemRequirementDto>> Create([FromBody] CreateSystemRequirementRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateSystemRequirementCommand
        {
            GameId = request.GameId,
            RequirementType = request.RequirementType,
            OsVersion = request.OsVersion,
            Processor = request.Processor,
            MemoryRamGb = request.MemoryRamGb,
            Graphics = request.Graphics,
            StorageGb = request.StorageGb
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<SystemRequirementDto>>(
            r => Ok(SystemRequirementDto.FromDomainModel(r)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<ActionResult<SystemRequirementDto>> Update([FromRoute] Guid id, [FromBody] UpdateSystemRequirementRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateSystemRequirementCommand
        {
            SystemRequirementId = id,
            OsVersion = request.OsVersion,
            Processor = request.Processor,
            MemoryRamGb = request.MemoryRamGb,
            Graphics = request.Graphics,
            StorageGb = request.StorageGb
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<SystemRequirementDto>>(
            r => Ok(SystemRequirementDto.FromDomainModel(r)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<ActionResult<SystemRequirementDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteSystemRequirementCommand { SystemRequirementId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<SystemRequirementDto>>(
            r => Ok(SystemRequirementDto.FromDomainModel(r)),
            e => e.ToObjectResult()
        );
    }
}