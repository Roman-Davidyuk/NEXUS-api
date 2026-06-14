using Domain.SystemRequirements;

namespace Application.SystemRequirements.Exceptions;

public class SystemRequirementExceptions(SystemRequirementId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public SystemRequirementId SystemRequirementId { get; } = id;
}

public class SystemRequirementNotFoundException(SystemRequirementId id) 
    : SystemRequirementExceptions(id, $"System requirement with id {id.Value} not found");

public class GameForRequirementNotFoundException(Guid gameId) 
    : SystemRequirementExceptions(SystemRequirementId.Empty(), $"Game with id {gameId} not found. Cannot attach system requirements.");

public class SystemRequirementUnknownException(SystemRequirementId id, Exception innerException) 
    : SystemRequirementExceptions(id, "Unknown exception during system requirement operation", innerException);