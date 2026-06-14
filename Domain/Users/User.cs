using Domain.ChatParticipants;
using Domain.Friendships;
using Domain.Games;
using Domain.Libraries;
using Domain.Messages;
using Domain.Orders;
using Domain.Reviews;
using Domain.Roles;
using Domain.Studios;
using Domain.UserAchievements;
using Domain.UserProfiles;

namespace Domain.Users;

public class User
{
    public UserId Id { get; }
    public string Username { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public decimal WalletBalance { get; private set; } 
    public DateTime CreatedAt { get; private set; }
    public RoleId RoleId { get; private set; }
    public Role? Role { get; set; }

    public ICollection<UserProfile> UserProfiles { get; } = []; 
    public ICollection<Studio> Studios { get; } = [];
    public ICollection<Review> Reviews { get; } = [];
    public ICollection<Order> Orders { get; } = [];
    public ICollection<LibraryItem> Library { get; } = [];
    public ICollection<UserAchievement> Achievements { get; } = [];
    public ICollection<Friendship> RequestedFriendships { get; } = [];
    public ICollection<Friendship> AddressedFriendships { get; } = [];
    public ICollection<ChatParticipant> ChatParticipations { get; } = [];
    public ICollection<Message> Messages { get; } = [];
    public ICollection<Game> UploadedGames { get; } = [];    

    private User(UserId id, string username, string email, string passwordHash, RoleId roleId)
    {
        Id = id;
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        RoleId = roleId;
        WalletBalance = 0m; 
        CreatedAt = DateTime.UtcNow;
    }

    public static User New(UserId id, string username, string email, string passwordHash, RoleId roleId) =>
        new(id, username, email, passwordHash, roleId);
    
    public void UpdateRole(RoleId roleId)
    {
        RoleId = roleId;
    }
    
    public void TopUpBalance(decimal amount)
    {
        if (amount <= 0) return; 

        WalletBalance += amount;
    }
    
    public void SpendFunds(decimal amount)
    {
        if (amount <= 0 || WalletBalance < amount) return;

        WalletBalance -= amount;
    }
}