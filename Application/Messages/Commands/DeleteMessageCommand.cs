using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Messages.Exceptions;
using Domain.Messages;
using MediatR;

namespace Application.Messages.Commands;

public record DeleteMessageCommand : IRequest<Result<Message, MessageExceptions>>
{
    public required Guid MessageId { get; init; }
}

public class DeleteMessageCommandHandler(IMessageRepository messageRepository, IMessageQueries messageQueries)
    : IRequestHandler<DeleteMessageCommand, Result<Message, MessageExceptions>>
{
    public async Task<Result<Message, MessageExceptions>> Handle(DeleteMessageCommand request, CancellationToken cancellationToken)
    {
        var messageId = new MessageId(request.MessageId);
        var existingMessage = await messageQueries.GetById(messageId, cancellationToken);

        return await existingMessage.Match<Task<Result<Message, MessageExceptions>>>(
            async message => await DeleteEntity(message, cancellationToken),
            () => Task.FromResult<Result<Message, MessageExceptions>>(new MessageNotFoundException(messageId))
        );
    }

    private async Task<Result<Message, MessageExceptions>> DeleteEntity(Message message, CancellationToken cancellationToken)
    {
        try
        {
            return await messageRepository.Delete(message, cancellationToken);
        }
        catch (Exception exception)
        {
            return new MessageUnknownException(message.Id, exception);
        }
    }
}