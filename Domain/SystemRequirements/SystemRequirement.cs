using Domain.Games;

namespace Domain.SystemRequirements;

public class SystemRequirement
{
    public SystemRequirementId Id { get; }
    public GameId GameId { get; private set; }
    public Game? Game { get; }
    public string RequirementType { get; private set; } 
    public string OsVersion { get; private set; }
    public string Processor { get; private set; }
    public int MemoryRamGb { get; private set; }
    public string Graphics { get; private set; }
    public double StorageGb { get; private set; }

    private SystemRequirement(SystemRequirementId id, GameId gameId, string requirementType, 
        string osVersion, string processor, int memoryRamGb, string graphics, double storageGb)
    {
        Id = id;
        GameId = gameId;
        RequirementType = requirementType;
        OsVersion = osVersion;
        Processor = processor;
        MemoryRamGb = memoryRamGb;
        Graphics = graphics;
        StorageGb = storageGb;
    }

    public static SystemRequirement New(SystemRequirementId id, GameId gameId, string requirementType, 
        string osVersion, string processor, int memoryRamGb, string graphics, double storageGb) => 
        new(id, gameId, requirementType, osVersion, processor, memoryRamGb, graphics, storageGb);

    public void UpdateDetails(string osVersion, string processor, int memoryRamGb, string graphics, double storageGb)
    {
        OsVersion = osVersion;
        Processor = processor;
        MemoryRamGb = memoryRamGb;
        Graphics = graphics;
        StorageGb = storageGb;
    }
}