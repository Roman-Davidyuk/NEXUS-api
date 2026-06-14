using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Messages.Exceptions;
using Domain.Chats;
using Domain.Messages;
using Domain.Users;
using MediatR;

namespace Application.Messages.Commands;

public record SendMessageCommand : IRequest<Result<Message, MessageExceptions>>
{
    public required Guid ChatId { get; init; }
    public required Guid SenderId { get; init; }
    public required string Content { get; init; }
}

public class SendMessageCommandHandler(
    IMessageRepository messageRepository,
    IChatQueries chatQueries)
    : IRequestHandler<SendMessageCommand, Result<Message, MessageExceptions>>
{
    public async Task<Result<Message, MessageExceptions>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var chatId = new ChatId(request.ChatId);
        var chatResult = await chatQueries.GetById(chatId, cancellationToken);

        return await chatResult.Match<Task<Result<Message, MessageExceptions>>>(
            async chat => await CreateEntity(chat.Id, new UserId(request.SenderId), request.Content, cancellationToken),
            () => Task.FromResult<Result<Message, MessageExceptions>>(new ChatForMessageNotFoundException(request.ChatId))
        );
    }

    private async Task<Result<Message, MessageExceptions>> CreateEntity(ChatId chatId, UserId senderId, string content, CancellationToken cancellationToken)
    {
        try
        {
            var entity = Message.New(MessageId.New(), chatId, senderId, content);
            return await messageRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new MessageUnknownException(MessageId.Empty(), exception);
        }
    }
}