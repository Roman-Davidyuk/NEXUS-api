using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Reviews.Commands;
using Domain.Games;
using Domain.Reviews;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("reviews/v1/[controller]")]
[ApiController]
public class ReviewController(ISender sender, IReviewQueries reviewQueries) : ControllerBase
{
    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<ReviewDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await reviewQueries.GetById(new ReviewId(id), cancellationToken);
        return entity.Match<ActionResult<ReviewDto>>(
            r => Ok(ReviewDto.FromDomainModel(r)),
            () => NotFound()
        );
    }

    [HttpGet("[action]/game/{gameId:guid}")]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> GetByGameId([FromRoute] Guid gameId, CancellationToken cancellationToken)
    {
        var entities = await reviewQueries.GetByGameId(new GameId(gameId), cancellationToken);
        return entities.Select(ReviewDto.FromDomainModel).ToList();
    }

    [HttpGet("[action]/user/{userId:guid}")]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> GetByUserId([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var entities = await reviewQueries.GetByUserId(new UserId(userId), cancellationToken);
        return entities.Select(ReviewDto.FromDomainModel).ToList();
    }

    [HttpPost("[action]/{userId:guid}")]
    public async Task<ActionResult<ReviewDto>> Create([FromRoute] Guid userId, [FromBody] CreateReviewRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateReviewCommand
        {
            UserId = userId,
            GameId = request.GameId,
            Content = request.Content,
            IsRecommended = request.IsRecommended
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<ReviewDto>>(
            r => Ok(ReviewDto.FromDomainModel(r)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}")]
    public async Task<ActionResult<ReviewDto>> Update([FromRoute] Guid id, [FromBody] UpdateReviewRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateReviewCommand
        {
            ReviewId = id,
            Content = request.Content,
            IsRecommended = request.IsRecommended
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<ReviewDto>>(
            r => Ok(ReviewDto.FromDomainModel(r)),
            e => e.ToObjectResult()
        );
    }

    [HttpDelete("[action]/{id:guid}")]
    public async Task<ActionResult<ReviewDto>> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteReviewCommand { ReviewId = id };
        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<ReviewDto>>(
            r => Ok(ReviewDto.FromDomainModel(r)),
            e => e.ToObjectResult()
        );
    }
}