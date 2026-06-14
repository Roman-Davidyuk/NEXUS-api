using Domain.Messages;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IMessageRepository
{
    Task<Option<Message>> GetByIdWithTracking(MessageId id, CancellationToken cancellationToken);
    Task<Message> Add(Message message, CancellationToken cancellationToken);
    Task<Message> Update(Message message, CancellationToken cancellationToken);
    Task<Message> Delete(Message message, CancellationToken cancellationToken);
}