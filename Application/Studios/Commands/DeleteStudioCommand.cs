using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Studios.Exceptions;
using Domain.Studios;
using MediatR;

namespace Application.Studios.Commands;

public record DeleteStudioCommand : IRequest<Result<Studio, StudioExceptions>>
{
    public required Guid StudioId { get; init; }
}

public class DeleteStudioCommandHandler(IStudioRepository studioRepository, IStudioQueries studioQueries)
    : IRequestHandler<DeleteStudioCommand, Result<Studio, StudioExceptions>>
{
    public async Task<Result<Studio, StudioExceptions>> Handle(DeleteStudioCommand request, CancellationToken cancellationToken)
    {
        var studioId = new StudioId(request.StudioId);
        var existingStudio = await studioQueries.GetById(studioId, cancellationToken);

        return await existingStudio.Match<Task<Result<Studio, StudioExceptions>>>(
            async studio => await DeleteEntity(studio, cancellationToken),
            () => Task.FromResult<Result<Studio, StudioExceptions>>(new StudioNotFoundException(studioId))
        );
    }

    private async Task<Result<Studio, StudioExceptions>> DeleteEntity(Studio studio, CancellationToken cancellationToken)
    {
        try
        {
            return await studioRepository.Delete(studio, cancellationToken);
        }
        catch (Exception exception)
        {
            return new StudioUnknownException(studio.Id, exception);
        }
    }
}