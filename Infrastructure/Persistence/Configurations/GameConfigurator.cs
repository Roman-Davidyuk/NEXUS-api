using Domain.Games;
using Domain.Studios;
using Domain.Users;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class GameConfigurator : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new GameId(x));

        builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
        builder.Property(x => x.ShortDescription).IsRequired().HasMaxLength(500);
        builder.Property(x => x.FullDescription).IsRequired();
        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(20);
        builder.Property(x => x.CoverImageUrl).HasMaxLength(500);
        builder.Property(x => x.GameBuildUrl).HasMaxLength(500);
        builder.Property(x => x.Version).HasMaxLength(20);

        builder.Property(x => x.ReleaseDate).HasConversion(new DateTimeUtcConverter()).IsRequired(false);
        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter());
        builder.Property(x => x.UpdatedAt).HasConversion(new DateTimeUtcConverter());

        builder.Property(x => x.UploaderId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne(x => x.Uploader)
            .WithMany(x => x.UploadedGames)
            .HasForeignKey(x => x.UploaderId)
            .HasConstraintName("fk_games_users_uploader_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.DeveloperId).HasConversion(x => x.Value, x => new StudioId(x));
        builder.HasOne(x => x.Developer)
            .WithMany(x => x.DevelopedGames)
            .HasForeignKey(x => x.DeveloperId)
            .HasConstraintName("fk_games_studios_developer_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.PublisherId).HasConversion(x => x.Value, x => new StudioId(x));
        builder.HasOne(x => x.Publisher)
            .WithMany(x => x.PublishedGames)
            .HasForeignKey(x => x.PublisherId)
            .HasConstraintName("fk_games_studios_publisher_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}