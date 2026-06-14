namespace Domain.Studios;

public record StudioId(Guid Value)
{
    public static StudioId New() => new(Guid.NewGuid());
    public static StudioId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}