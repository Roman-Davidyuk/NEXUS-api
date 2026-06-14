using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.SystemRequirements.Exceptions;
using Domain.SystemRequirements;
using MediatR;

namespace Application.SystemRequirements.Commands;

public record DeleteSystemRequirementCommand : IRequest<Result<SystemRequirement, SystemRequirementExceptions>>
{
    public required Guid SystemRequirementId { get; init; }
}

public class DeleteSystemRequirementCommandHandler(
    ISystemRequirementRepository requirementRepository, 
    ISystemRequirementQueries requirementQueries)
    : IRequestHandler<DeleteSystemRequirementCommand, Result<SystemRequirement, SystemRequirementExceptions>>
{
    public async Task<Result<SystemRequirement, SystemRequirementExceptions>> Handle(DeleteSystemRequirementCommand request, CancellationToken cancellationToken)
    {
        var requirementId = new SystemRequirementId(request.SystemRequirementId);
        var existingRequirement = await requirementQueries.GetById(requirementId, cancellationToken);

        return await existingRequirement.Match<Task<Result<SystemRequirement, SystemRequirementExceptions>>>(
            async req => await DeleteEntity(req, cancellationToken),
            () => Task.FromResult<Result<SystemRequirement, SystemRequirementExceptions>>(new SystemRequirementNotFoundException(requirementId))
        );
    }

    private async Task<Result<SystemRequirement, SystemRequirementExceptions>> DeleteEntity(SystemRequirement requirement, CancellationToken cancellationToken)
    {
        try
        {
            return await requirementRepository.Delete(requirement, cancellationToken);
        }
        catch (Exception exception)
        {
            return new SystemRequirementUnknownException(requirement.Id, exception);
        }
    }
}