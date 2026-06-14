using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Chats.Commands;
using Domain.Chats;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("chats/v1")]
[ApiController]
public class ChatController(ISender sender, IChatQueries chatQueries) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ChatDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await chatQueries.GetById(new ChatId(id), cancellationToken);
        return entity.Match<ActionResult<ChatDto>>(
            c => Ok(ChatDto.FromDomainModel(c)),
            () => NotFound()
        );
    }

    [HttpPost]
    public async Task<ActionResult<ChatDto>> Create([FromBody] CreateChatRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateChatCommand
        {
            ChatType = request.ChatType,
            Name = request.Name
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<ChatDto>>(
            c => Ok(ChatDto.FromDomainModel(c)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ChatDto>> UpdateName([FromRoute] Guid id, [FromBody] UpdateChatRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateChatCommand
        {
            ChatId = id,
            Name = request.Name
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<ChatDto>>(
            c => Ok(ChatDto.FromDomainModel(c)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ChatDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteChatCommand { ChatId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<ChatDto>>(
            c => Ok(ChatDto.FromDomainModel(c)),
            e => e.ToObjectResult()
        );
    }
    
    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<IReadOnlyList<ChatDto>>> GetUserChats([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var entities = await chatQueries.GetChatsByUserId(new UserId(userId), cancellationToken);
        return entities.Select(ChatDto.FromDomainModel).ToList();
    }
}