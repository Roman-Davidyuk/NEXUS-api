using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.SystemRequirements.Exceptions;
using Domain.SystemRequirements;
using MediatR;

namespace Application.SystemRequirements.Commands;

public record UpdateSystemRequirementCommand : IRequest<Result<SystemRequirement, SystemRequirementExceptions>>
{
    public required Guid SystemRequirementId { get; init; }
    public required string OsVersion { get; init; }
    public required string Processor { get; init; }
    public required int MemoryRamGb { get; init; }
    public required string Graphics { get; init; }
    public required double StorageGb { get; init; }
}

public class UpdateSystemRequirementCommandHandler(ISystemRequirementRepository requirementRepository)
    : IRequestHandler<UpdateSystemRequirementCommand, Result<SystemRequirement, SystemRequirementExceptions>>
{
    public async Task<Result<SystemRequirement, SystemRequirementExceptions>> Handle(UpdateSystemRequirementCommand request, CancellationToken cancellationToken)
    {
        var requirementId = new SystemRequirementId(request.SystemRequirementId);
        var existingRequirement = await requirementRepository.GetByIdWithTracking(requirementId, cancellationToken);

        return await existingRequirement.Match<Task<Result<SystemRequirement, SystemRequirementExceptions>>>(
            async req => await UpdateEntity(req, request, cancellationToken),
            () => Task.FromResult<Result<SystemRequirement, SystemRequirementExceptions>>(new SystemRequirementNotFoundException(requirementId))
        );
    }

    private async Task<Result<SystemRequirement, SystemRequirementExceptions>> UpdateEntity(
        SystemRequirement requirement, UpdateSystemRequirementCommand request, CancellationToken cancellationToken)
    {
        try
        {
            requirement.UpdateDetails(
                request.OsVersion,
                request.Processor,
                request.MemoryRamGb,
                request.Graphics,
                request.StorageGb
            );

            return await requirementRepository.Update(requirement, cancellationToken);
        }
        catch (Exception exception)
        {
            return new SystemRequirementUnknownException(requirement.Id, exception);
        }
    }
}