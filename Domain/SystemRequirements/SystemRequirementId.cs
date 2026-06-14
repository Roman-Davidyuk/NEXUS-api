namespace Domain.SystemRequirements;

public record SystemRequirementId(Guid Value)
{
    public static SystemRequirementId New() => new(Guid.NewGuid());
    public static SystemRequirementId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}