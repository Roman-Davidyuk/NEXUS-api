using Domain.Games;
using Domain.Libraries;
using Domain.Users;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class LibraryItemConfigurator : IEntityTypeConfiguration<LibraryItem>
{
    public void Configure(EntityTypeBuilder<LibraryItem> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new LibraryItemId(x));

        builder.Property(x => x.AcquiredAt).HasConversion(new DateTimeUtcConverter());
        builder.Property(x => x.LastPlayedAt).HasConversion(new DateTimeUtcConverter()).IsRequired(false);
        builder.Property(x => x.PlaytimeMinutes).IsRequired().HasDefaultValue(0);

        builder.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne(x => x.User)
            .WithMany(x => x.Library)
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_library_items_users_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.GameId).HasConversion(x => x.Value, x => new GameId(x));
        builder.HasOne(x => x.Game)
            .WithMany(x => x.LibraryItems)
            .HasForeignKey(x => x.GameId)
            .HasConstraintName("fk_library_items_games_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}