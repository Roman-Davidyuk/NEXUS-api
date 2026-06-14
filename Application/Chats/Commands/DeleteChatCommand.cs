using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Chats.Exceptions;
using Domain.Chats;
using MediatR;

namespace Application.Chats.Commands;

public record DeleteChatCommand : IRequest<Result<Chat, ChatExceptions>>
{
    public required Guid ChatId { get; init; }
}

public class DeleteChatCommandHandler(IChatRepository chatRepository, IChatQueries chatQueries)
    : IRequestHandler<DeleteChatCommand, Result<Chat, ChatExceptions>>
{
    public async Task<Result<Chat, ChatExceptions>> Handle(DeleteChatCommand request, CancellationToken cancellationToken)
    {
        var chatId = new ChatId(request.ChatId);
        var existingChat = await chatQueries.GetById(chatId, cancellationToken);

        return await existingChat.Match<Task<Result<Chat, ChatExceptions>>>(
            async chat => await DeleteEntity(chat, cancellationToken),
            () => Task.FromResult<Result<Chat, ChatExceptions>>(new ChatNotFoundException(chatId))
        );
    }

    private async Task<Result<Chat, ChatExceptions>> DeleteEntity(Chat chat, CancellationToken cancellationToken)
    {
        try
        {
            return await chatRepository.Delete(chat, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ChatUnknownException(chat.Id, exception);
        }
    }
}