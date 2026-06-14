using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Studios.Exceptions;
using Domain.Studios;
using Domain.Users;
using MediatR;

namespace Application.Studios.Commands;

public record CreateStudioCommand : IRequest<Result<Studio, StudioExceptions>>
{
    public required Guid UserId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
}

public class CreateStudioCommandHandler(IStudioRepository studioRepository)
    : IRequestHandler<CreateStudioCommand, Result<Studio, StudioExceptions>>
{
    public async Task<Result<Studio, StudioExceptions>> Handle(CreateStudioCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = Studio.New(
                StudioId.New(),
                new UserId(request.UserId),
                request.Title,
                request.Description
            );

            return await studioRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new StudioUnknownException(StudioId.Empty(), exception);
        }
    }
}