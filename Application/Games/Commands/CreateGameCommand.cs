using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Games.Exceptions;
using Application.Services.S3;
using Domain.Games;
using Domain.Studios;
using Domain.Users;
using FluentValidation;
using MediatR;

namespace Application.Games.Commands;

public record CreateGameCommand : IRequest<Result<Game, GameExceptions>>
{
    public required Guid UploaderId { get; init; }
    public required Guid DeveloperId { get; init; }
    public required Guid PublisherId { get; init; }
    public required string Title { get; init; }
    public required string ShortDescription { get; init; }
    public required string FullDescription { get; init; }
    public required decimal Price { get; init; }
    
    public Stream? CoverImageStream { get; init; }
    public string? FileName { get; init; }
    public string? ContentType { get; init; }
}

public class CreateGameCommandHandler(
    IGameRepository gameRepository, 
    IStudioQueries studioQueries, 
    IS3FileService s3FileService)
    : IRequestHandler<CreateGameCommand, Result<Game, GameExceptions>>
{
    public async Task<Result<Game, GameExceptions>> Handle(CreateGameCommand request, CancellationToken cancellationToken)
    {
        var devId = new StudioId(request.DeveloperId);
        var devResult = await studioQueries.GetSummaryById(devId, cancellationToken);
        
        return await devResult.Match<Task<Result<Game, GameExceptions>>>(
            async dev => await CreateEntity(dev.Id, request, cancellationToken),
            () => Task.FromResult<Result<Game, GameExceptions>>(new StudioForGameNotFoundException(request.DeveloperId))
        );
    }

    private async Task<Result<Game, GameExceptions>> CreateEntity(
        StudioId developerId, 
        CreateGameCommand request, 
        CancellationToken cancellationToken)
    {
        try
        {
            string coverUrl = string.Empty;
            
            if (request.CoverImageStream is not null && !string.IsNullOrWhiteSpace(request.FileName))
            {
                var uniqueName = $"games/covers/{Guid.NewGuid()}_{request.FileName}";
                coverUrl = await s3FileService.UploadAsync(
                    request.CoverImageStream, 
                    uniqueName, 
                    request.ContentType ?? "image/jpeg", 
                    cancellationToken);
            }

            var entity = Game.New(
                GameId.New(),
                new UserId(request.UploaderId),
                developerId,
                new StudioId(request.PublisherId),
                request.Title,
                request.ShortDescription,
                request.FullDescription,
                request.Price,
                coverUrl
            );

            return await gameRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new GameUnknownException(GameId.Empty(), exception);
        }
    }
}