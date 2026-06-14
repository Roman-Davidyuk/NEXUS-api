using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.ChatParticipants.Commands;
using Domain.Chats;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("chat-participants/v1")]
[ApiController]
public class ChatParticipantController(ISender sender, IChatParticipantQueries participantQueries) : ControllerBase
{
    [HttpGet("chat/{chatId:guid}")]
    public async Task<ActionResult<IReadOnlyList<ChatParticipantDto>>> GetByChatId([FromRoute] Guid chatId, CancellationToken cancellationToken)
    {
        var entities = await participantQueries.GetByChatId(new ChatId(chatId), cancellationToken);
        return entities.Select(ChatParticipantDto.FromDomainModel).ToList();
    }

    [HttpPost("chat/{chatId:guid}")]
    public async Task<ActionResult<ChatParticipantDto>> Add([FromRoute] Guid chatId, [FromBody] AddParticipantRequest request, CancellationToken cancellationToken)
    {
        var command = new AddParticipantCommand
        {
            ChatId = chatId,
            UserId = request.UserId
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<ChatParticipantDto>>(
            p => Ok(ChatParticipantDto.FromDomainModel(p)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("{id:guid}/read")]
    public async Task<ActionResult<ChatParticipantDto>> UpdateLastRead([FromRoute] Guid id, [FromBody] UpdateLastReadMessageRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateLastReadMessageCommand
        {
            ChatParticipantId = id,
            LastReadMessageId = request.LastReadMessageId
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<ChatParticipantDto>>(
            p => Ok(ChatParticipantDto.FromDomainModel(p)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ChatParticipantDto>> Remove([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new RemoveParticipantCommand { ChatParticipantId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<ChatParticipantDto>>(
            p => Ok(ChatParticipantDto.FromDomainModel(p)),
            e => e.ToObjectResult()
        );
    }
}