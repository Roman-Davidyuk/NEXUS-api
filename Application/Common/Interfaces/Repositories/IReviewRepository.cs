using Domain.Reviews;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IReviewRepository
{
    Task<Option<Review>> GetByIdWithTracking(ReviewId id, CancellationToken cancellationToken);
    Task<Review> Add(Review review, CancellationToken cancellationToken);
    Task<Review> Update(Review review, CancellationToken cancellationToken);
    Task<Review> Delete(Review review, CancellationToken cancellationToken);
}