using Domain.Reviews;

namespace Api.Dtos;

public record ReviewDto(
    Guid Id,
    Guid UserId,
    Guid GameId,
    string Content,
    bool IsRecommended,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static ReviewDto FromDomainModel(Review review)
        => new(
            Id: review.Id.Value,
            UserId: review.UserId.Value,
            GameId: review.GameId.Value,
            Content: review.Content,
            IsRecommended: review.IsRecommended,
            CreatedAt: review.CreatedAt,
            UpdatedAt: review.UpdatedAt
        );
}

public record CreateReviewRequest(Guid GameId, string Content, bool IsRecommended);
public record UpdateReviewRequest(string Content, bool IsRecommended);