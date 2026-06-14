using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Chats.Exceptions;
using Domain.Chats;
using MediatR;

namespace Application.Chats.Commands;

public record UpdateChatCommand : IRequest<Result<Chat, ChatExceptions>>
{
    public required Guid ChatId { get; init; }
    public required string Name { get; init; }
}

public class UpdateChatCommandHandler(IChatRepository chatRepository)
    : IRequestHandler<UpdateChatCommand, Result<Chat, ChatExceptions>>
{
    public async Task<Result<Chat, ChatExceptions>> Handle(UpdateChatCommand request, CancellationToken cancellationToken)
    {
        var chatId = new ChatId(request.ChatId);
        var existingChat = await chatRepository.GetByIdWithTracking(chatId, cancellationToken);

        return await existingChat.Match<Task<Result<Chat, ChatExceptions>>>(
            async chat => await UpdateEntity(chat, request.Name, cancellationToken),
            () => Task.FromResult<Result<Chat, ChatExceptions>>(new ChatNotFoundException(chatId))
        );
    }

    private async Task<Result<Chat, ChatExceptions>> UpdateEntity(Chat chat, string name, CancellationToken cancellationToken)
    {
        try
        {
            chat.UpdateName(name);
            return await chatRepository.Update(chat, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ChatUnknownException(chat.Id, exception);
        }
    }
}