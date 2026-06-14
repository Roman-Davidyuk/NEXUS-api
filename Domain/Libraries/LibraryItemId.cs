namespace Domain.Libraries;

public record LibraryItemId(Guid Value)
{
    public static LibraryItemId New() => new(Guid.NewGuid());
    public static LibraryItemId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}