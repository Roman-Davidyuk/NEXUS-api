using Domain.Medias;
using Microsoft.AspNetCore.Http;

namespace Api.Dtos;

public record MediaDto(
    Guid Id,
    Guid GameId,
    string MediaType,
    string Url)
{
    public static MediaDto FromDomainModel(Media media)
        => new(
            Id: media.Id.Value,
            GameId: media.GameId.Value,
            MediaType: media.MediaType,
            Url: media.Url
        );
}

public record UploadGameMediaRequest(
    Guid GameId,
    string MediaType,
    IFormFile File
);