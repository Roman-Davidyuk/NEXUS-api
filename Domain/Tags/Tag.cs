using Domain.GameTags;

namespace Domain.Tags;

public class Tag
{
    public TagId Id { get; }
    public string Name { get; private set; }
    public ICollection<GameTag> GameTags { get; } = [];

    private Tag(TagId id, string name)
    {
        Id = id;
        Name = name;
    }

    public static Tag New(TagId id, string name) => new(id, name);

    public void UpdateName(string name)
    {
        Name = name;
    }
}