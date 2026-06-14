using Domain.GameTags;

namespace Api.Dtos;

public record GameTagDto(
    Guid Id,
    Guid GameId,
    Guid TagId,
    string? TagName)
{
    public static GameTagDto FromDomainModel(GameTag gt)
        => new(
            Id: gt.Id.Value,
            GameId: gt.GameId.Value,
            TagId: gt.TagId.Value,
            TagName: gt.Tag?.Name
        );
}

public record AddTagToGameRequest(Guid TagId);

public record AddTagsToGameRequest(List<Guid> TagIds);