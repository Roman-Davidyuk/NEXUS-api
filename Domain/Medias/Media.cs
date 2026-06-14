using Domain.Games;

namespace Domain.Medias;

public class Media
{
    public MediaId Id { get; }
    public GameId GameId { get; private set; }
    public Game? Game { get; }
    public string MediaType { get; private set; } 
    public string Url { get; private set; }

    private Media(MediaId id, GameId gameId, string mediaType, string url)
    {
        Id = id;
        GameId = gameId;
        MediaType = mediaType;
        Url = url;
    }

    public static Media New(MediaId id, GameId gameId, string mediaType, string url) => 
        new(id, gameId, mediaType, url);
}