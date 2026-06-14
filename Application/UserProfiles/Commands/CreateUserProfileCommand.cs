using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.UserProfiles.Exceptions;
using Domain.UserProfiles;
using Domain.Users;
using MediatR;

namespace Application.UserProfiles.Commands;

public record CreateUserProfileCommand : IRequest<Result<UserProfile, UserProfileExceptions>>
{
    public required Guid UserId { get; init; }
    public required string DisplayName { get; init; }
    public string Bio { get; init; } = string.Empty;
}

public class CreateUserProfileCommandHandler(
    IUserProfileRepository profileRepository,
    IUserProfileQueries profileQueries)
    : IRequestHandler<CreateUserProfileCommand, Result<UserProfile, UserProfileExceptions>>
{
    public async Task<Result<UserProfile, UserProfileExceptions>> Handle(CreateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        
        var existingProfile = await profileQueries.GetByUserId(userId, cancellationToken);
        
        return await existingProfile.Match<Task<Result<UserProfile, UserProfileExceptions>>>(
            p => Task.FromResult<Result<UserProfile, UserProfileExceptions>>(new UserProfileAlreadyExistsException(request.UserId)),
            async () => await CreateEntity(userId, request.DisplayName, request.Bio, cancellationToken)
        );
    }

    private async Task<Result<UserProfile, UserProfileExceptions>> CreateEntity(
        UserId userId, string displayName, string bio, CancellationToken cancellationToken)
    {
        try
        {
            var entity = UserProfile.New(
                UserProfileId.New(),
                userId,
                displayName,
                bio,
                avatarUrl: string.Empty,
                backgroundUrl: string.Empty
            );

            return await profileRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UserProfileUnknownException(UserProfileId.Empty(), exception);
        }
    }
}