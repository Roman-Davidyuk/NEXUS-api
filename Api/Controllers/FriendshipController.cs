using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Friendships.Commands;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("friends/v1")]
[ApiController]
public class FriendshipController(ISender sender, IFriendshipQueries friendshipQueries) : ControllerBase
{
    [HttpGet("[action]/{userId:guid}")]
    public async Task<ActionResult<IReadOnlyList<FriendshipDto>>> GetUserRelations([FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var entities = await friendshipQueries.GetByUserId(new UserId(userId), cancellationToken);
        return entities.Select(FriendshipDto.FromDomainModel).ToList();
    }

    [HttpPost("[action]/{requesterId:guid}")]
    public async Task<ActionResult<FriendshipDto>> SendRequest([FromRoute] Guid requesterId,
        [FromBody] SendFriendRequestRequest request, CancellationToken cancellationToken)
    {
        var command = new SendFriendRequestCommand
        {
            RequesterId = requesterId,
            AddresseeId = request.AddresseeId
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<FriendshipDto>>(
            f => Ok(FriendshipDto.FromDomainModel(f)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}/accept")]
    public async Task<ActionResult<FriendshipDto>> AcceptRequest([FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var command = new AcceptFriendRequestCommand { FriendshipId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<FriendshipDto>>(
            f => Ok(FriendshipDto.FromDomainModel(f)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}/block")]
    public async Task<ActionResult<FriendshipDto>> BlockUser([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new BlockFriendshipCommand { FriendshipId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<FriendshipDto>>(
            f => Ok(FriendshipDto.FromDomainModel(f)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("{id:guid}/unblock")]
    public async Task<ActionResult<FriendshipDto>> UnblockUser([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new UnblockFriendshipCommand { FriendshipId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<FriendshipDto>>(
            f => Ok(FriendshipDto.FromDomainModel(f)),
            e => e.ToObjectResult()
        );
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<FriendshipDto>> RemoveRelation([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new RemoveFriendshipCommand { FriendshipId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<FriendshipDto>>(
            f => Ok(FriendshipDto.FromDomainModel(f)),
            e => e.ToObjectResult()
        );
    }
}