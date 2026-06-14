using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Achievements.Commands;
using Domain.Achievements;
using Domain.Games;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("achievements/v1")]
[ApiController]
public class AchievementController(ISender sender, IAchievementQueries achievementQueries) : ControllerBase
{
    [HttpGet("[action]")]
    public async Task<ActionResult<IReadOnlyList<AchievementDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await achievementQueries.GetAll(cancellationToken);
        
        return entities.Select(AchievementDto.FromDomainModel).ToList();
    }

    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<AchievementDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await achievementQueries.GetById(new AchievementId(id), cancellationToken);
        
        return entity.Match<ActionResult<AchievementDto>>(
            a => Ok(AchievementDto.FromDomainModel(a)),
            () => NotFound()
        );
    }

    [HttpGet("[action]/game/{gameId:guid}")]
    public async Task<ActionResult<IReadOnlyList<AchievementDto>>> GetByGameId([FromRoute] Guid gameId, CancellationToken cancellationToken)
    {
        var entities = await achievementQueries.GetByGameId(new GameId(gameId), cancellationToken);
        
        return entities.Select(AchievementDto.FromDomainModel).ToList();
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<AchievementDto>> Create([FromForm] CreateAchievementRequest request, CancellationToken cancellationToken)
    {
        Stream? fileStream = request.IconFile?.OpenReadStream();

        try
        {
            var command = new CreateAchievementCommand
            {
                GameId = request.GameId,
                Title = request.Title,
                Description = request.Description,
                IsHidden = request.IsHidden,
                IconFile = fileStream,
                FileName = request.IconFile?.FileName,
                ContentType = request.IconFile?.ContentType
            };

            var result = await sender.Send(command, cancellationToken);
            
            return result.Match<ActionResult<AchievementDto>>(
                a => Ok(AchievementDto.FromDomainModel(a)),
                e => e.ToObjectResult()
            );
        }
        finally
        {
            if (fileStream != null)
            {
                await fileStream.DisposeAsync();
            }
        }
    }

    [HttpPut("[action]/{id:guid}/icon")]
    public async Task<ActionResult<AchievementDto>> UploadIcon([FromRoute] Guid id, [FromForm] UploadAchievementIconRequest request, CancellationToken cancellationToken)
    {
        await using var stream = request.IconFile.OpenReadStream();

        var command = new UploadAchievementIconCommand
        {
            AchievementId = id,
            IconFile = stream,
            FileName = request.IconFile.FileName,
            ContentType = request.IconFile.ContentType
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<AchievementDto>>(
            a => Ok(AchievementDto.FromDomainModel(a)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<ActionResult<AchievementDto>> Update([FromRoute] Guid id, [FromBody] UpdateAchievementRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateAchievementCommand
        {
            AchievementId = id,
            Title = request.Title,
            Description = request.Description,
            IsHidden = request.IsHidden
        };

        var result = await sender.Send(command, cancellationToken);
        
        return result.Match<ActionResult<AchievementDto>>(
            a => Ok(AchievementDto.FromDomainModel(a)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<ActionResult<AchievementDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteAchievementCommand
        {
            AchievementId = id
        };

        var result = await sender.Send(command, cancellationToken);
        
        return result.Match<ActionResult<AchievementDto>>(
            a => Ok(AchievementDto.FromDomainModel(a)),
            e => e.ToObjectResult()
        );
    }
}