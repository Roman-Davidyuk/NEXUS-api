using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.SystemRequirements.Exceptions;
using Domain.Games;
using Domain.SystemRequirements;
using MediatR;

namespace Application.SystemRequirements.Commands;

public record CreateSystemRequirementCommand : IRequest<Result<SystemRequirement, SystemRequirementExceptions>>
{
    public required Guid GameId { get; init; }
    public required string RequirementType { get; init; }
    public required string OsVersion { get; init; }
    public required string Processor { get; init; }
    public required int MemoryRamGb { get; init; }
    public required string Graphics { get; init; }
    public required double StorageGb { get; init; }
}

public class CreateSystemRequirementCommandHandler(
    ISystemRequirementRepository requirementRepository,
    IGameQueries gameQueries)
    : IRequestHandler<CreateSystemRequirementCommand, Result<SystemRequirement, SystemRequirementExceptions>>
{
    public async Task<Result<SystemRequirement, SystemRequirementExceptions>> Handle(CreateSystemRequirementCommand request, CancellationToken cancellationToken)
    {
        var gameId = new GameId(request.GameId);
        var gameResult = await gameQueries.GetSummaryById(gameId, cancellationToken);

        return await gameResult.Match<Task<Result<SystemRequirement, SystemRequirementExceptions>>>(
            async game => await CreateEntity(game.Id, request, cancellationToken),
            () => Task.FromResult<Result<SystemRequirement, SystemRequirementExceptions>>(new GameForRequirementNotFoundException(request.GameId))
        );
    }

    private async Task<Result<SystemRequirement, SystemRequirementExceptions>> CreateEntity(
        GameId gameId, CreateSystemRequirementCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entity = SystemRequirement.New(
                SystemRequirementId.New(),
                gameId,
                request.RequirementType,
                request.OsVersion,
                request.Processor,
                request.MemoryRamGb,
                request.Graphics,
                request.StorageGb
            );

            return await requirementRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new SystemRequirementUnknownException(SystemRequirementId.Empty(), exception);
        }
    }
}