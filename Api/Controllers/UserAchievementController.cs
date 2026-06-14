using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.UserAchievements.Commands;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("user-achievements/v1")]
[ApiController]
public class UserAchievementController(ISender sender, IUserAchievementQueries userAchievementQueries) : ControllerBase
{
    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<IReadOnlyList<UserAchievementDto>>> GetByUserId([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var entities = await userAchievementQueries.GetByUserId(new UserId(userId), cancellationToken);
        return entities.Select(UserAchievementDto.FromDomainModel).ToList();
    }

    [HttpPost("user/{userId:guid}/unlock")]
    public async Task<ActionResult<UserAchievementDto>> Unlock([FromRoute] Guid userId, [FromBody] UnlockAchievementRequest request, CancellationToken cancellationToken)
    {
        var command = new UnlockAchievementCommand
        {
            UserId = userId,
            AchievementId = request.AchievementId
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<UserAchievementDto>>(
            ua => Ok(UserAchievementDto.FromDomainModel(ua)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<UserAchievementDto>> Remove([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new RemoveUserAchievementCommand { UserAchievementId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<UserAchievementDto>>(
            ua => Ok(UserAchievementDto.FromDomainModel(ua)),
            e => e.ToObjectResult()
        );
    }
}