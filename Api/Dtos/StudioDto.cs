using Domain.Studios;

namespace Api.Dtos;

public record StudioDto(
    Guid Id,
    Guid UserId,
    string Title,
    string Description,
    DateTime CreatedAt)
{
    public static StudioDto FromDomainModel(Studio studio)
        => new(
            Id: studio.Id.Value,
            UserId: studio.UserId.Value,
            Title: studio.Title,
            Description: studio.Description,
            CreatedAt: studio.CreatedAt
        );
}

public record CreateStudioRequest(Guid UserId, string Title, string Description);
public record UpdateStudioRequest(string Title, string Description);