using Domain.Games;
using Domain.Tags;

namespace Domain.GameTags;

public class GameTag
{
    public GameTagId Id { get; }
    public GameId GameId { get; private set; }
    public Game? Game { get; }
    public TagId TagId { get; private set; }
    public Tag? Tag { get; }

    private GameTag(GameTagId id, GameId gameId, TagId tagId)
    {
        Id = id;
        GameId = gameId;
        TagId = tagId;
    }

    public static GameTag New(GameTagId id, GameId gameId, TagId tagId) => 
        new(id, gameId, tagId);
}