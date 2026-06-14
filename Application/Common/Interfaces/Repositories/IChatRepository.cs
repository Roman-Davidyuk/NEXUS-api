using Domain.Chats;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IChatRepository
{
    Task<Option<Chat>> GetByIdWithTracking(ChatId id, CancellationToken cancellationToken);
    Task<Chat> Add(Chat chat, CancellationToken cancellationToken);
    Task<Chat> Update(Chat chat, CancellationToken cancellationToken);
    Task<Chat> Delete(Chat chat, CancellationToken cancellationToken);
}