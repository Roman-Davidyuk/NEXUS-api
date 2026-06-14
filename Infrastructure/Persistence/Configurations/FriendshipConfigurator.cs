using Domain.Friendships;
using Domain.Users;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class FriendshipConfigurator : IEntityTypeConfiguration<Friendship>
{
    public void Configure(EntityTypeBuilder<Friendship> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new FriendshipId(x));

        builder.Property(x => x.Status).IsRequired().HasMaxLength(20);
        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter());
        builder.Property(x => x.RespondedAt).HasConversion(new DateTimeUtcConverter()).IsRequired(false);

        builder.Property(x => x.RequesterId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne(x => x.Requester)
            .WithMany(x => x.RequestedFriendships)
            .HasForeignKey(x => x.RequesterId)
            .HasConstraintName("fk_friendships_requester_users_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.AddresseeId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne(x => x.Addressee)
            .WithMany(x => x.AddressedFriendships)
            .HasForeignKey(x => x.AddresseeId)
            .HasConstraintName("fk_friendships_addressee_users_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}