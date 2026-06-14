using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.ChatParticipants.Exceptions;
using Domain.ChatParticipants;
using Domain.Messages;
using MediatR;

namespace Application.ChatParticipants.Commands;

public record UpdateLastReadMessageCommand : IRequest<Result<ChatParticipant, ChatParticipantExceptions>>
{
    public required Guid ChatParticipantId { get; init; }
    public required Guid LastReadMessageId { get; init; }
}

public class UpdateLastReadMessageCommandHandler(IChatParticipantRepository participantRepository)
    : IRequestHandler<UpdateLastReadMessageCommand, Result<ChatParticipant, ChatParticipantExceptions>>
{
    public async Task<Result<ChatParticipant, ChatParticipantExceptions>> Handle(UpdateLastReadMessageCommand request, CancellationToken cancellationToken)
    {
        var participantId = new ChatParticipantId(request.ChatParticipantId);
        var existingParticipant = await participantRepository.GetByIdWithTracking(participantId, cancellationToken);

        return await existingParticipant.Match<Task<Result<ChatParticipant, ChatParticipantExceptions>>>(
            async participant => await UpdateEntity(participant, new MessageId(request.LastReadMessageId), cancellationToken),
            () => Task.FromResult<Result<ChatParticipant, ChatParticipantExceptions>>(new ChatParticipantNotFoundException(participantId))
        );
    }

    private async Task<Result<ChatParticipant, ChatParticipantExceptions>> UpdateEntity(ChatParticipant participant, MessageId messageId, CancellationToken cancellationToken)
    {
        try
        {
            participant.UpdateLastReadMessage(messageId);
            return await participantRepository.Update(participant, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ChatParticipantUnknownException(participant.Id, exception);
        }
    }
}