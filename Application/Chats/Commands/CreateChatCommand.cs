using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Chats.Exceptions;
using Domain.Chats;
using MediatR;

namespace Application.Chats.Commands;

public record CreateChatCommand : IRequest<Result<Chat, ChatExceptions>>
{
    public required string ChatType { get; init; } 
    public string? Name { get; init; }
}

public class CreateChatCommandHandler(IChatRepository chatRepository)
    : IRequestHandler<CreateChatCommand, Result<Chat, ChatExceptions>>
{
    private readonly string[] _allowedTypes = { "Direct", "Group" };

    public async Task<Result<Chat, ChatExceptions>> Handle(CreateChatCommand request, CancellationToken cancellationToken)
    {
        if (!_allowedTypes.Contains(request.ChatType))
            return new InvalidChatTypeException(request.ChatType);

        try
        {
            var entity = Chat.New(ChatId.New(), request.ChatType, request.Name);
            return await chatRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ChatUnknownException(ChatId.Empty(), exception);
        }
    }
}