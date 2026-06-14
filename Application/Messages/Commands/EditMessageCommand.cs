using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Messages.Exceptions;
using Domain.Messages;
using MediatR;

namespace Application.Messages.Commands;

public record EditMessageCommand : IRequest<Result<Message, MessageExceptions>>
{
    public required Guid MessageId { get; init; }
    public required string NewContent { get; init; }
}

public class EditMessageCommandHandler(IMessageRepository messageRepository)
    : IRequestHandler<EditMessageCommand, Result<Message, MessageExceptions>>
{
    public async Task<Result<Message, MessageExceptions>> Handle(EditMessageCommand request, CancellationToken cancellationToken)
    {
        var messageId = new MessageId(request.MessageId);
        var existingMessage = await messageRepository.GetByIdWithTracking(messageId, cancellationToken);

        return await existingMessage.Match<Task<Result<Message, MessageExceptions>>>(
            async message => await EditEntity(message, request.NewContent, cancellationToken),
            () => Task.FromResult<Result<Message, MessageExceptions>>(new MessageNotFoundException(messageId))
        );
    }

    private async Task<Result<Message, MessageExceptions>> EditEntity(Message message, string newContent, CancellationToken cancellationToken)
    {
        try
        {
            message.UpdateContent(newContent); 
            return await messageRepository.Update(message, cancellationToken);
        }
        catch (Exception exception)
        {
            return new MessageUnknownException(message.Id, exception);
        }
    }
}