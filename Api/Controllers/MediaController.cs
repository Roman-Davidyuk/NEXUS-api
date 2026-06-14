using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Medias.Commands;
using Domain.Games;
using Domain.Medias;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("media/v1")]
[ApiController]
public class MediaController(ISender sender, IMediaQueries mediaQueries) : ControllerBase
{
    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<MediaDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await mediaQueries.GetById(new MediaId(id), cancellationToken);
        return entity.Match<ActionResult<MediaDto>>(
            m => Ok(MediaDto.FromDomainModel(m)),
            () => NotFound()
        );
    }

    [HttpGet("[action]/game/{gameId:guid}")]
    public async Task<ActionResult<IReadOnlyList<MediaDto>>> GetByGameId([FromRoute] Guid gameId, CancellationToken cancellationToken)
    {
        var entities = await mediaQueries.GetByGameId(new GameId(gameId), cancellationToken);
        return entities.Select(MediaDto.FromDomainModel).ToList();
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<MediaDto>> Upload([FromForm] UploadGameMediaRequest request, CancellationToken cancellationToken)
    {
        await using var stream = request.File.OpenReadStream();

        var command = new UploadMediaCommand
        {
            GameId = request.GameId,
            MediaType = request.MediaType,
            FileStream = stream,
            FileName = request.File.FileName,
            ContentType = request.File.ContentType
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<MediaDto>>(
            m => Ok(MediaDto.FromDomainModel(m)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<ActionResult<MediaDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteMediaCommand { MediaId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<MediaDto>>(
            m => Ok(MediaDto.FromDomainModel(m)),
            e => e.ToObjectResult()
        );
    }
}