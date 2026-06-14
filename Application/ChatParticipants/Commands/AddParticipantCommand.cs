using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.ChatParticipants.Exceptions;
using Domain.ChatParticipants;
using Domain.Chats;
using Domain.Users;
using MediatR;

namespace Application.ChatParticipants.Commands;

public record AddParticipantCommand : IRequest<Result<ChatParticipant, ChatParticipantExceptions>>
{
    public required Guid ChatId { get; init; }
    public required Guid UserId { get; init; }
}

public class AddParticipantCommandHandler(
    IChatParticipantRepository participantRepository,
    IChatParticipantQueries participantQueries)
    : IRequestHandler<AddParticipantCommand, Result<ChatParticipant, ChatParticipantExceptions>>
{
    public async Task<Result<ChatParticipant, ChatParticipantExceptions>> Handle(AddParticipantCommand request, CancellationToken cancellationToken)
    {
        var chatId = new ChatId(request.ChatId);
        var userId = new UserId(request.UserId);
        
        var existing = await participantQueries.GetByChatAndUserId(chatId, userId, cancellationToken);

        return await existing.Match<Task<Result<ChatParticipant, ChatParticipantExceptions>>>(
            p => Task.FromResult<Result<ChatParticipant, ChatParticipantExceptions>>(new UserAlreadyInChatException(request.ChatId, request.UserId)),
            async () => await CreateEntity(chatId, userId, cancellationToken)
        );
    }

    private async Task<Result<ChatParticipant, ChatParticipantExceptions>> CreateEntity(ChatId chatId, UserId userId, CancellationToken cancellationToken)
    {
        try
        {
            var entity = ChatParticipant.New(ChatParticipantId.New(), chatId, userId);
            return await participantRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ChatParticipantUnknownException(ChatParticipantId.Empty(), exception);
        }
    }
}