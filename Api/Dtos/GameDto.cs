using Domain.Games;
using Microsoft.AspNetCore.Http;

namespace Api.Dtos;

public record GameDto(
    Guid Id, Guid UploaderId, Guid DeveloperId, Guid PublisherId,
    string Title, string ShortDescription, string FullDescription,
    decimal Price, string Status, string CoverImageUrl, string? GameBuildUrl, string Version)
{
    public static GameDto FromDomainModel(Game game)
        => new(
            Id: game.Id.Value, UploaderId: game.UploaderId.Value,
            DeveloperId: game.DeveloperId.Value, PublisherId: game.PublisherId.Value,
            Title: game.Title, ShortDescription: game.ShortDescription, FullDescription: game.FullDescription,
            Price: game.Price, Status: game.Status, CoverImageUrl: game.CoverImageUrl,
            GameBuildUrl: game.GameBuildUrl, Version: game.Version
        );
}

public record CreateGameRequest(
    Guid UploaderId, Guid DeveloperId, Guid PublisherId,
    string Title, string ShortDescription, string FullDescription,
    decimal Price, IFormFile CoverImage
);

public record UpdateGameRequest(
    string Title, string ShortDescription, string FullDescription, decimal Price
);

public class UpdateGameStatusRequest
{
    public required string Status { get; init; }
}