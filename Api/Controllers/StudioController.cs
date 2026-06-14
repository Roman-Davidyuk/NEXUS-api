using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Studios.Commands;
using Domain.Studios;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("studios/v1/[controller]")]
[ApiController]
public class StudioController(ISender sender, IStudioQueries studioQueries) : ControllerBase
{
    [HttpGet("[action]")]
    public async Task<ActionResult<IReadOnlyList<StudioDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await studioQueries.GetAll(cancellationToken);
        return entities.Select(StudioDto.FromDomainModel).ToList();
    }

    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<StudioDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await studioQueries.GetById(new StudioId(id), cancellationToken);
        return entity.Match<ActionResult<StudioDto>>(
            s => Ok(StudioDto.FromDomainModel(s)),
            () => NotFound()
        );
    }

    [HttpGet("[action]/user/{userId:guid}")]
    public async Task<ActionResult<StudioDto>> GetByUserId([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var entity = await studioQueries.GetByUserId(new UserId(userId), cancellationToken);
        return entity.Match<ActionResult<StudioDto>>(
            s => Ok(StudioDto.FromDomainModel(s)),
            () => NotFound($"Studio for user {userId} not found.")
        );
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<StudioDto>> Create([FromBody] CreateStudioRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateStudioCommand
        {
            UserId = request.UserId,
            Title = request.Title,
            Description = request.Description
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<StudioDto>>(
            s => Ok(StudioDto.FromDomainModel(s)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<ActionResult<StudioDto>> Update([FromRoute] Guid id, [FromBody] UpdateStudioRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateStudioCommand
        {
            StudioId = id,
            Title = request.Title,
            Description = request.Description
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<StudioDto>>(
            s => Ok(StudioDto.FromDomainModel(s)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<ActionResult<StudioDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteStudioCommand { StudioId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<StudioDto>>(
            s => Ok(StudioDto.FromDomainModel(s)),
            e => e.ToObjectResult()
        );
    }
}