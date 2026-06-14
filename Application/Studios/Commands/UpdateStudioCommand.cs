using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Studios.Exceptions;
using Domain.Studios;
using MediatR;

namespace Application.Studios.Commands;

public record UpdateStudioCommand : IRequest<Result<Studio, StudioExceptions>>
{
    public required Guid StudioId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
}

public class UpdateStudioCommandHandler(IStudioRepository studioRepository)
    : IRequestHandler<UpdateStudioCommand, Result<Studio, StudioExceptions>>
{
    public async Task<Result<Studio, StudioExceptions>> Handle(UpdateStudioCommand request, CancellationToken cancellationToken)
    {
        var studioId = new StudioId(request.StudioId);
        var existingStudio = await studioRepository.GetByIdWithTracking(studioId, cancellationToken);

        return await existingStudio.Match<Task<Result<Studio, StudioExceptions>>>(
            async studio => await UpdateEntity(studio, request.Title, request.Description, cancellationToken),
            () => Task.FromResult<Result<Studio, StudioExceptions>>(new StudioNotFoundException(studioId))
        );
    }

    private async Task<Result<Studio, StudioExceptions>> UpdateEntity(
        Studio studio, string title, string description, CancellationToken cancellationToken)
    {
        try
        {
            studio.UpdateDetails(title, description);
            return await studioRepository.Update(studio, cancellationToken);
        }
        catch (Exception exception)
        {
            return new StudioUnknownException(studio.Id, exception);
        }
    }
}