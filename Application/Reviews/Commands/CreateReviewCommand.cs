using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Reviews.Exceptions;
using Domain.Games;
using Domain.Reviews;
using Domain.Users;
using MediatR;

namespace Application.Reviews.Commands;

public record CreateReviewCommand : IRequest<Result<Review, ReviewExceptions>>
{
    public required Guid UserId { get; init; }
    public required Guid GameId { get; init; }
    public required string Content { get; init; }
    public required bool IsRecommended { get; init; }
}

public class CreateReviewCommandHandler(
    IReviewRepository reviewRepository,
    IReviewQueries reviewQueries)
    : IRequestHandler<CreateReviewCommand, Result<Review, ReviewExceptions>>
{
    public async Task<Result<Review, ReviewExceptions>> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        var gameId = new GameId(request.GameId);
        
        var existingReview = await reviewQueries.GetByUserAndGameId(userId, gameId, cancellationToken);

        return await existingReview.Match<Task<Result<Review, ReviewExceptions>>>(
            r => Task.FromResult<Result<Review, ReviewExceptions>>(new ReviewAlreadyExistsException(request.UserId, request.GameId)),
            async () => await CreateEntity(userId, gameId, request, cancellationToken)
        );
    }

    private async Task<Result<Review, ReviewExceptions>> CreateEntity(UserId userId, GameId gameId, CreateReviewCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = Review.New(ReviewId.New(), userId, gameId, request.Content, request.IsRecommended);
            return await reviewRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ReviewUnknownException(ReviewId.Empty(), exception);
        }
    }
}