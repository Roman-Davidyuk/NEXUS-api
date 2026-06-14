using Domain.ChatParticipants;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IChatParticipantRepository
{
    Task<Option<ChatParticipant>> GetByIdWithTracking(ChatParticipantId id, CancellationToken cancellationToken);
    Task<ChatParticipant> Add(ChatParticipant participant, CancellationToken cancellationToken);
    Task<ChatParticipant> Update(ChatParticipant participant, CancellationToken cancellationToken);
    Task<ChatParticipant> Delete(ChatParticipant participant, CancellationToken cancellationToken);
}