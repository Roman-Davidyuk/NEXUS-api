using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Games.Commands;
using Domain.Games;
using Domain.Studios;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("games/v1")]
[ApiController]
public class GameController(ISender sender, IGameQueries gameQueries) : ControllerBase
{
    [HttpGet("[action]")]
    public async Task<ActionResult<IReadOnlyList<GameDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await gameQueries.GetAll(cancellationToken);
        return entities.Select(GameDto.FromDomainModel).ToList();
    }

    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<GameDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await gameQueries.GetById(new GameId(id), cancellationToken);
        return entity.Match<ActionResult<GameDto>>(
            g => Ok(GameDto.FromDomainModel(g)),
            () => NotFound()
        );
    }

    [HttpGet("[action]")]
    public async Task<ActionResult<IReadOnlyList<GameDto>>> Search([FromQuery] string title, CancellationToken cancellationToken)
    {
        var entities = await gameQueries.SearchByTitle(title, cancellationToken);
        return entities.Select(GameDto.FromDomainModel).ToList();
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<GameDto>> Create([FromForm] CreateGameRequest request, CancellationToken cancellationToken)
    {
        await using var stream = request.CoverImage.OpenReadStream();
        
        var command = new CreateGameCommand
        {
            UploaderId = request.UploaderId,
            DeveloperId = request.DeveloperId,
            PublisherId = request.PublisherId,
            Title = request.Title,
            ShortDescription = request.ShortDescription,
            FullDescription = request.FullDescription,
            Price = request.Price,
            CoverImageStream = stream,
            FileName = request.CoverImage.FileName,
            ContentType = request.CoverImage.ContentType
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<GameDto>>(
            g => Ok(GameDto.FromDomainModel(g)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<ActionResult<GameDto>> Update([FromRoute] Guid id, [FromBody] UpdateGameRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateGameCommand
        {
            GameId = id,
            Title = request.Title,
            ShortDescription = request.ShortDescription,
            FullDescription = request.FullDescription,
            Price = request.Price
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<GameDto>>(
            g => Ok(GameDto.FromDomainModel(g)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<ActionResult<GameDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteGameCommand { GameId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<GameDto>>(
            g => Ok(GameDto.FromDomainModel(g)),
            e => e.ToObjectResult()
        );
    }
    
    [HttpPut("update-status/{id:guid}")]
    public async Task<ActionResult<GameDto>> UpdateStatus([FromRoute] Guid id, [FromBody] UpdateGameStatusRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateGameStatusCommand
        {
            GameId = id,
            Status = request.Status
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<GameDto>>(
            g => Ok(GameDto.FromDomainModel(g)),
            e => e.ToObjectResult()
        );
    }
}