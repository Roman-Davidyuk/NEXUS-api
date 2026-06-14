using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.UserProfiles.Commands;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("profiles/v1")]
[ApiController]
public class UserProfileController(ISender sender, IUserProfileQueries profileQueries) : ControllerBase
{
    [HttpGet("[action]/{userId:guid}")]
    public async Task<ActionResult<UserProfileDto>> GetByUserId([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var entity = await profileQueries.GetByUserId(new UserId(userId), cancellationToken);
        return entity.Match<ActionResult<UserProfileDto>>(
            p => Ok(UserProfileDto.FromDomainModel(p)),
            () => NotFound($"Profile for user {userId} not found.")
        );
    }
    
    [HttpPost("[action]")]
    public async Task<ActionResult<UserProfileDto>> Create([FromBody] CreateUserProfileRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateUserProfileCommand
        {
            UserId = request.UserId,
            DisplayName = request.DisplayName,
            Bio = request.Bio
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<UserProfileDto>>(
            p => Ok(UserProfileDto.FromDomainModel(p)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<ActionResult<UserProfileDto>> UpdateDetails([FromRoute] Guid id, [FromBody] UpdateUserProfileRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateUserProfileDetailsCommand
        {
            UserProfileId = id,
            DisplayName = request.DisplayName,
            Bio = request.Bio
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<UserProfileDto>>(
            p => Ok(UserProfileDto.FromDomainModel(p)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}/avatar")]
    public async Task<ActionResult<UserProfileDto>> UploadAvatar([FromRoute] Guid id, [FromForm] UploadImageRequest request, CancellationToken cancellationToken)
    {
        await using var stream = request.File.OpenReadStream();
        var command = new UploadAvatarCommand
        {
            UserProfileId = id,
            FileStream = stream,
            FileName = request.File.FileName,
            ContentType = request.File.ContentType
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<UserProfileDto>>(
            p => Ok(UserProfileDto.FromDomainModel(p)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}/background")]
    public async Task<ActionResult<UserProfileDto>> UploadBackground([FromRoute] Guid id, [FromForm] UploadImageRequest request, CancellationToken cancellationToken)
    {
        await using var stream = request.File.OpenReadStream();
        var command = new UploadBackgroundCommand
        {
            UserProfileId = id,
            FileStream = stream,
            FileName = request.File.FileName,
            ContentType = request.File.ContentType
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<UserProfileDto>>(
            p => Ok(UserProfileDto.FromDomainModel(p)),
            e => e.ToObjectResult()
        );
    }
}