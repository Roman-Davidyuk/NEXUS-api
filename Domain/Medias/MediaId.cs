namespace Domain.Medias;

public record MediaId(Guid Value)
{
    public static MediaId New() => new(Guid.NewGuid());
    public static MediaId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}