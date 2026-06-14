using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Messages.Commands;
using Domain.Chats;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("messages/v1/[controller]")]
[ApiController]
public class MessageController(ISender sender, IMessageQueries messageQueries) : ControllerBase
{
    [HttpGet("chat/{chatId:guid}")]
    public async Task<ActionResult<IReadOnlyList<MessageDto>>> GetByChatId([FromRoute] Guid chatId, CancellationToken cancellationToken)
    {
        var entities = await messageQueries.GetByChatId(new ChatId(chatId), cancellationToken);
        return entities.Select(MessageDto.FromDomainModel).ToList();
    }

    [HttpPost("chat/{chatId:guid}")]
    public async Task<ActionResult<MessageDto>> Send([FromRoute] Guid chatId, [FromBody] SendMessageRequest request, CancellationToken cancellationToken)
    {
        var command = new SendMessageCommand
        {
            ChatId = chatId,
            SenderId = request.SenderId,
            Content = request.Content
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<MessageDto>>(
            m => Ok(MessageDto.FromDomainModel(m)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MessageDto>> Edit([FromRoute] Guid id, [FromBody] EditMessageRequest request, CancellationToken cancellationToken)
    {
        var command = new EditMessageCommand
        {
            MessageId = id,
            NewContent = request.NewContent
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<MessageDto>>(
            m => Ok(MessageDto.FromDomainModel(m)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<MessageDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteMessageCommand { MessageId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<MessageDto>>(
            m => Ok(MessageDto.FromDomainModel(m)),
            e => e.ToObjectResult()
        );
    }
}