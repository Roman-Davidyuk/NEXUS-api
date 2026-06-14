using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.UserProfiles.Exceptions;
using Domain.UserProfiles;
using MediatR;

namespace Application.UserProfiles.Commands;

public record UpdateUserProfileDetailsCommand : IRequest<Result<UserProfile, UserProfileExceptions>>
{
    public required Guid UserProfileId { get; init; }
    public required string DisplayName { get; init; }
    public required string Bio { get; init; }
}

public class UpdateUserProfileDetailsCommandHandler(IUserProfileRepository profileRepository)
    : IRequestHandler<UpdateUserProfileDetailsCommand, Result<UserProfile, UserProfileExceptions>>
{
    public async Task<Result<UserProfile, UserProfileExceptions>> Handle(UpdateUserProfileDetailsCommand request, CancellationToken cancellationToken)
    {
        var profileId = new UserProfileId(request.UserProfileId);
        var existingProfile = await profileRepository.GetByIdWithTracking(profileId, cancellationToken);

        return await existingProfile.Match<Task<Result<UserProfile, UserProfileExceptions>>>(
            async profile => await UpdateEntity(profile, request.DisplayName, request.Bio, cancellationToken),
            () => Task.FromResult<Result<UserProfile, UserProfileExceptions>>(new UserProfileNotFoundException(profileId))
        );
    }

    private async Task<Result<UserProfile, UserProfileExceptions>> UpdateEntity(
        UserProfile profile, string displayName, string bio, CancellationToken cancellationToken)
    {
        try
        {
            profile.UpdateDetails(displayName, bio, profile.AvatarUrl, profile.BackgroundUrl);
            return await profileRepository.Update(profile, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UserProfileUnknownException(profile.Id, exception);
        }
    }
}