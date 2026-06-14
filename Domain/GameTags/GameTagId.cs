namespace Domain.GameTags;

public record GameTagId(Guid Value)
{
    public static GameTagId New() => new(Guid.NewGuid());
    public static GameTagId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}