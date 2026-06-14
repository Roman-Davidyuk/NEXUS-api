using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Reviews.Exceptions;
using Domain.Reviews;
using MediatR;

namespace Application.Reviews.Commands;

public record DeleteReviewCommand : IRequest<Result<Review, ReviewExceptions>>
{
    public required Guid ReviewId { get; init; }
}

public class DeleteReviewCommandHandler(IReviewRepository reviewRepository, IReviewQueries reviewQueries)
    : IRequestHandler<DeleteReviewCommand, Result<Review, ReviewExceptions>>
{
    public async Task<Result<Review, ReviewExceptions>> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
    {
        var reviewId = new ReviewId(request.ReviewId);
        var existingReview = await reviewQueries.GetById(reviewId, cancellationToken);

        return await existingReview.Match<Task<Result<Review, ReviewExceptions>>>(
            async review => await DeleteEntity(review, cancellationToken),
            () => Task.FromResult<Result<Review, ReviewExceptions>>(new ReviewNotFoundException(reviewId))
        );
    }

    private async Task<Result<Review, ReviewExceptions>> DeleteEntity(Review review, CancellationToken cancellationToken)
    {
        try
        {
            return await reviewRepository.Delete(review, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ReviewUnknownException(review.Id, exception);
        }
    }
}