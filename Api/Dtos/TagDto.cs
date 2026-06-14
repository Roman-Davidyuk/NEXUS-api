using Domain.Tags;

namespace Api.Dtos;

public record TagDto(
    Guid Id, 
    string Name)
{
    public static TagDto FromDomainModel(Tag tag)
        => new(
            Id: tag.Id.Value,
            Name: tag.Name
        );
}

public record CreateTagRequest(string Name);

public record UpdateTagRequest(string Name);