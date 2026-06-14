using Domain.Chats;
using Domain.Users;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IChatQueries
{
    Task<IReadOnlyList<Chat>> GetAll(CancellationToken cancellationToken);
    Task<Option<Chat>> GetById(ChatId id, CancellationToken cancellationToken);
    Task<Option<Chat>> GetSummaryById(ChatId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Chat>> GetChatsByUserId(UserId userId, CancellationToken cancellationToken);
}