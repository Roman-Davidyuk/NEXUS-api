using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Reviews.Exceptions;
using Domain.Reviews;
using MediatR;

namespace Application.Reviews.Commands;

public record UpdateReviewCommand : IRequest<Result<Review, ReviewExceptions>>
{
    public required Guid ReviewId { get; init; }
    public required string Content { get; init; }
    public required bool IsRecommended { get; init; }
}

public class UpdateReviewCommandHandler(IReviewRepository reviewRepository)
    : IRequestHandler<UpdateReviewCommand, Result<Review, ReviewExceptions>>
{
    public async Task<Result<Review, ReviewExceptions>> Handle(UpdateReviewCommand request, CancellationToken cancellationToken)
    {
        var reviewId = new ReviewId(request.ReviewId);
        var existingReview = await reviewRepository.GetByIdWithTracking(reviewId, cancellationToken);

        return await existingReview.Match<Task<Result<Review, ReviewExceptions>>>(
            async review => await UpdateEntity(review, request, cancellationToken),
            () => Task.FromResult<Result<Review, ReviewExceptions>>(new ReviewNotFoundException(reviewId))
        );
    }

    private async Task<Result<Review, ReviewExceptions>> UpdateEntity(Review review, UpdateReviewCommand request, CancellationToken cancellationToken)
    {
        try
        {
            review.UpdateDetails(request.Content, request.IsRecommended);
            return await reviewRepository.Update(review, cancellationToken);
        }
        catch (Exception exception)
        {
            return new ReviewUnknownException(review.Id, exception);
        }
    }
}