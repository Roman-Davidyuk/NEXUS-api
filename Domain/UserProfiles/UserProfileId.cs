namespace Domain.UserProfiles;

public record UserProfileId(Guid Value)
{
    public static UserProfileId New() => new(Guid.NewGuid());
    public static UserProfileId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}