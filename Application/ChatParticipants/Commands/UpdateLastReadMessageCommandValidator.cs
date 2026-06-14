using FluentValidation;

namespace Application.ChatParticipants.Commands;

public class UpdateLastReadMessageCommandValidator : AbstractValidator<UpdateLastReadMessageCommand>
{
    public UpdateLastReadMessageCommandValidator()
    {
        RuleFor(x => x.ChatParticipantId).NotEmpty();
        RuleFor(x => x.LastReadMessageId).NotEmpty();
    }
}