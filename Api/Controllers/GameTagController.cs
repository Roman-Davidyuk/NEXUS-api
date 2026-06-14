using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.GameTags.Commands;
using Domain.Games;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("gametags/v1/[controller]")]
[ApiController]
public class GameTagController(ISender sender, IGameTagQueries gameTagQueries) : ControllerBase
{
    [HttpGet("game/{gameId:guid}")]
    public async Task<ActionResult<IReadOnlyList<GameTagDto>>> GetTagsByGameId([FromRoute] Guid gameId, CancellationToken cancellationToken)
    {
        var entities = await gameTagQueries.GetByGameId(new GameId(gameId), cancellationToken);
        return entities.Select(GameTagDto.FromDomainModel).ToList();
    }

    [HttpPost("game/{gameId:guid}/attach")]
    public async Task<ActionResult<GameTagDto>> AttachTag([FromRoute] Guid gameId, [FromBody] AddTagToGameRequest request, CancellationToken cancellationToken)
    {
        var command = new AddTagToGameCommand
        {
            GameId = gameId,
            TagId = request.TagId
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<GameTagDto>>(
            gt => Ok(GameTagDto.FromDomainModel(gt)),
            e => e.ToObjectResult()
        );
    }
    
    [HttpPost("game/{gameId:guid}/attach-multiple")]
    public async Task<ActionResult<IReadOnlyList<GameTagDto>>> AttachMultipleTags(
        [FromRoute] Guid gameId, 
        [FromBody] AddTagsToGameRequest request, 
        CancellationToken cancellationToken)
    {
        var command = new AddTagsToGameCommand
        {
            GameId = gameId,
            TagIds = request.TagIds
        };

        var result = await sender.Send(command, cancellationToken);
        
        return result.Match<ActionResult<IReadOnlyList<GameTagDto>>>(
            list => Ok(list.Select(GameTagDto.FromDomainModel).ToList()),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("game/{gameId:guid}/detach/{tagId:guid}")]
    public async Task<ActionResult<GameTagDto>> DetachTag([FromRoute] Guid gameId, [FromRoute] Guid tagId, CancellationToken cancellationToken)
    {
        var command = new RemoveTagFromGameCommand
        {
            GameId = gameId,
            TagId = tagId
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<GameTagDto>>(
            gt => Ok(GameTagDto.FromDomainModel(gt)),
            e => e.ToObjectResult()
        );
    }
}