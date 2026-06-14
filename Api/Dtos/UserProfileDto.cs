using Domain.UserProfiles;
using Microsoft.AspNetCore.Http;

namespace Api.Dtos;

public record UserProfileDto(
    Guid Id,
    Guid UserId,
    string DisplayName,
    string Bio,
    string AvatarUrl,
    string BackgroundUrl)
{
    public static UserProfileDto FromDomainModel(UserProfile profile)
        => new(
            Id: profile.Id.Value,
            UserId: profile.UserId.Value,
            DisplayName: profile.DisplayName,
            Bio: profile.Bio,
            AvatarUrl: profile.AvatarUrl,
            BackgroundUrl: profile.BackgroundUrl
        );
}

public record CreateUserProfileRequest(
    Guid UserId,
    string DisplayName,
    string Bio
);

public record UpdateUserProfileRequest(string DisplayName, string Bio);
public record UploadImageRequest(IFormFile File);