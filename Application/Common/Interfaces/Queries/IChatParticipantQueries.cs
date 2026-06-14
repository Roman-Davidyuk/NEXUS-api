using Domain.ChatParticipants;
using Domain.Chats;
using Domain.Users;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IChatParticipantQueries
{
    Task<IReadOnlyList<ChatParticipant>> GetAll(CancellationToken cancellationToken);
    Task<Option<ChatParticipant>> GetById(ChatParticipantId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ChatParticipant>> GetByChatId(ChatId chatId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ChatParticipant>> GetByUserId(UserId userId, CancellationToken cancellationToken);
    Task<Option<ChatParticipant>> GetByChatAndUserId(ChatId chatId, UserId userId, CancellationToken cancellationToken);
}