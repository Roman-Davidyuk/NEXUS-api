using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Tags.Commands;
using Domain.Tags;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("tags/v1/[controller]")]
[ApiController]
public class TagController(ISender sender, ITagQueries tagQueries) : ControllerBase
{
    [HttpGet("[action]")]
    public async Task<ActionResult<IReadOnlyList<TagDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await tagQueries.GetAll(cancellationToken);

        return entities.Select(TagDto.FromDomainModel).ToList();
    }

    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<TagDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await tagQueries.GetById(new TagId(id), cancellationToken);

        return entity.Match<ActionResult<TagDto>>(
            t => Ok(TagDto.FromDomainModel(t)),
            () => NotFound()
        );
    }
    
    [HttpGet("[action]")]
    public async Task<ActionResult<TagDto>> GetByName([FromQuery] string name, CancellationToken cancellationToken)
    {
        var entity = await tagQueries.GetByName(name, cancellationToken);

        return entity.Match<ActionResult<TagDto>>(
            t => Ok(TagDto.FromDomainModel(t)),
            () => NotFound()
        );
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<TagDto>> Create([FromBody] CreateTagRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateTagCommand
        {
            Name = request.Name
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<TagDto>>(
            t => Ok(TagDto.FromDomainModel(t)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<ActionResult<TagDto>> Update([FromRoute] Guid id, [FromBody] UpdateTagRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateTagCommand
        {
            TagId = id,
            Name = request.Name
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<TagDto>>(
            t => Ok(TagDto.FromDomainModel(t)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<ActionResult<TagDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteTagCommand
        {
            TagId = id
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<TagDto>>(
            t => Ok(TagDto.FromDomainModel(t)),
            e => e.ToObjectResult()
        );
    }
}