using Domain.SystemRequirements;

namespace Api.Dtos;

public record SystemRequirementDto(
    Guid Id,
    Guid GameId,
    string RequirementType,
    string OsVersion,
    string Processor,
    int MemoryRamGb,
    string Graphics,
    double StorageGb)
{
    public static SystemRequirementDto FromDomainModel(SystemRequirement req)
        => new(
            Id: req.Id.Value,
            GameId: req.GameId.Value,
            RequirementType: req.RequirementType,
            OsVersion: req.OsVersion,
            Processor: req.Processor,
            MemoryRamGb: req.MemoryRamGb,
            Graphics: req.Graphics,
            StorageGb: req.StorageGb
        );
}

public record CreateSystemRequirementRequest(
    Guid GameId,
    string RequirementType,
    string OsVersion,
    string Processor,
    int MemoryRamGb,
    string Graphics,
    double StorageGb
);

public record UpdateSystemRequirementRequest(
    string OsVersion,
    string Processor,
    int MemoryRamGb,
    string Graphics,
    double StorageGb
);