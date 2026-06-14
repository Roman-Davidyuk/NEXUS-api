using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.UserProfiles.Exceptions;
using Application.Services.S3;
using Domain.UserProfiles;
using MediatR;

namespace Application.UserProfiles.Commands;

public record UploadBackgroundCommand : IRequest<Result<UserProfile, UserProfileExceptions>>
{
    public required Guid UserProfileId { get; init; }
    public required Stream FileStream { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
}

public class UploadBackgroundCommandHandler(IUserProfileRepository profileRepository, IS3FileService s3FileService)
    : IRequestHandler<UploadBackgroundCommand, Result<UserProfile, UserProfileExceptions>>
{
    public async Task<Result<UserProfile, UserProfileExceptions>> Handle(UploadBackgroundCommand request, CancellationToken cancellationToken)
    {
        var profileId = new UserProfileId(request.UserProfileId);
        var existingProfile = await profileRepository.GetByIdWithTracking(profileId, cancellationToken);

        return await existingProfile.Match<Task<Result<UserProfile, UserProfileExceptions>>>(
            async profile => await ProcessUpload(profile, request.FileStream, request.FileName, request.ContentType, cancellationToken),
            () => Task.FromResult<Result<UserProfile, UserProfileExceptions>>(new UserProfileNotFoundException(profileId))
        );
    }

    private async Task<Result<UserProfile, UserProfileExceptions>> ProcessUpload(
        UserProfile profile, Stream stream, string fileName, string contentType, CancellationToken cancellationToken)
    {
        try
        {
            if (!string.IsNullOrEmpty(profile.BackgroundUrl))
            {
                var oldFileName = Path.GetFileName(new Uri(profile.BackgroundUrl).LocalPath);
                await s3FileService.DeleteAsync(oldFileName, cancellationToken);
            }

            var newFileName = $"backgrounds/{Guid.NewGuid()}_{fileName}";
            var url = await s3FileService.UploadAsync(stream, newFileName, contentType, cancellationToken);

            profile.UpdateDetails(profile.DisplayName, profile.Bio, profile.AvatarUrl, url);
            return await profileRepository.Update(profile, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UserProfileUnknownException(profile.Id, exception);
        }
    }
}