using Domain.Achievements;
using Domain.GameTags;
using Domain.Libraries;
using Domain.Medias;
using Domain.OrderItems;
using Domain.Reviews;
using Domain.Users;
using Domain.Studios;
using Domain.SystemRequirements;

namespace Domain.Games;

public class Game
{
    public GameId Id { get; }
    public UserId UploaderId { get; private set; }
    public User? Uploader { get; }
    
    public StudioId DeveloperId { get; private set; }
    public Studio? Developer { get; }
    
    public StudioId PublisherId { get; private set; }
    public Studio? Publisher { get; }

    public string Title { get; private set; }
    public string ShortDescription { get; private set; }
    public string FullDescription { get; private set; }
    
    public decimal Price { get; private set; }
    public string Status { get; private set; } 
    public DateTime? ReleaseDate { get; private set; }
    
    public string CoverImageUrl { get; private set; }
    public string? GameBuildUrl { get; private set; }
    public string Version { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    
    public ICollection<SystemRequirement> SystemRequirements { get; } = [];
    public ICollection<Media> Medias { get; } = [];
    public ICollection<GameTag> GameTags { get; } = [];
    public ICollection<Achievement> Achievements { get; } = [];
    public ICollection<Review> Reviews { get; } = [];
    public ICollection<LibraryItem> LibraryItems { get; } = [];
    public ICollection<OrderItem> OrderItems { get; } = [];

    private Game(GameId id, UserId uploaderId, StudioId developerId, StudioId publisherId, 
        string title, string shortDescription, string fullDescription, decimal price, string coverImageUrl)
    {
        Id = id;
        UploaderId = uploaderId;
        DeveloperId = developerId;
        PublisherId = publisherId;
        Title = title;
        ShortDescription = shortDescription;
        FullDescription = fullDescription;
        Price = price;
        Status = "Draft";
        CoverImageUrl = coverImageUrl;
        Version = "1.0.0";
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Game New(GameId id, UserId uploaderId, StudioId developerId, StudioId publisherId, 
        string title, string shortDescription, string fullDescription, decimal price, string coverImageUrl) =>
        new(id, uploaderId, developerId, publisherId, title, shortDescription, fullDescription, price, coverImageUrl);

    public void UpdateStatus(string status)
    {
        Status = status;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateBuild(string gameBuildUrl, string version)
    {
        GameBuildUrl = gameBuildUrl;
        Version = version;
        UpdatedAt = DateTime.UtcNow;
    }
}