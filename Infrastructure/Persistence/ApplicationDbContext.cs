using System.Reflection;
using Domain.Achievements;
using Domain.ChatParticipants;
using Domain.Chats;
using Domain.Friendships;
using Domain.Games;
using Domain.GameTags;
using Domain.Libraries;
using Domain.Medias;
using Domain.Messages;
using Domain.OrderItems;
using Domain.Orders;
using Domain.Reviews;
using Domain.Roles;
using Domain.Studios;
using Domain.SystemRequirements;
using Domain.Tags;
using Domain.UserAchievements;
using Domain.UserProfiles;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Friendship> Friendships { get; set; }
    
    public DbSet<Studio> Studios { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<SystemRequirement> SystemRequirements { get; set; }
    public DbSet<Media> Medias { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<GameTag> GameTags { get; set; }
    
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<LibraryItem> LibraryItems { get; set; }
    public DbSet<Review> Reviews { get; set; }
    
    public DbSet<Achievement> Achievements { get; set; }
    public DbSet<UserAchievement> UserAchievements { get; set; }
    
    public DbSet<Chat> Chats { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<ChatParticipant> ChatParticipants { get; set; }
     
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);
    }
}