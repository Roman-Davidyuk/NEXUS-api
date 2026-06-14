using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.ChatParticipants.Exceptions;
using Domain.ChatParticipants;
using MediatR;

namespace Application.ChatParticipants.Commands;

public record RemoveParticipantCommand : IRequest<Result<ChatParticipant, ChatParticipantExceptions>>
{
    public required Guid ChatParticipantId { get; init; }
}

public class RemoveParticipantCommandHandler(
    IChatParticipantRepository participantRepository,
    IChatParticipantQueries participantQueries)
    : IRequestHandler<RemoveParticipantCommand, Result<ChatParticipant, ChatParticipantExceptions>>
{
    public async Task<Result<ChatParticipant, ChatParticipantExceptions>> Handle(RemoveParticipantCommand request, CancellationToken cancellationToken)
    {
        var id = new ChatParticipantId(request.ChatParticipantId);
        var existing = await participantQueries.GetById(id, cancellationToken);

        return await existing.Match<Task<Result<ChatParticipant, ChatParticipantExceptions>>>(
            async p => await DeleteEntity(p, cancellationToken),
            () => Task.FromResult<Result<ChatParticipant, ChatParticipantExceptions>>(new ChatParticipantNotFoundException(id))
        );
    }

    private async Task<Result<ChatParticipant, ChatParticipantExceptions>> DeleteEntity(ChatParticipant participant, CancellationToken cancellationToken)
    {
        try
        {
            return await participantRepository.Delete(participant, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ChatParticipantUnknownException(participant.Id, exception);
        }
    }
}