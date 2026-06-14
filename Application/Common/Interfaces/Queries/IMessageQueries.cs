using Domain.Chats;
using Domain.Messages;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IMessageQueries
{
    Task<IReadOnlyList<Message>> GetAll(CancellationToken cancellationToken);
    Task<Option<Message>> GetById(MessageId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Message>> GetByChatId(ChatId chatId, CancellationToken cancellationToken);
}