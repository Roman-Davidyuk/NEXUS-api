using Domain.Games;
using Domain.GameTags;
using Domain.Tags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class GameTagConfigurator : IEntityTypeConfiguration<GameTag>
{
    public void Configure(EntityTypeBuilder<GameTag> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new GameTagId(x));

        builder.Property(x => x.GameId).HasConversion(x => x.Value, x => new GameId(x));
        builder.HasOne(x => x.Game)
            .WithMany(x => x.GameTags)
            .HasForeignKey(x => x.GameId)
            .HasConstraintName("fk_game_tags_games_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.TagId).HasConversion(x => x.Value, x => new TagId(x));
        builder.HasOne(x => x.Tag)
            .WithMany(x => x.GameTags)
            .HasForeignKey(x => x.TagId)
            .HasConstraintName("fk_game_tags_tags_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}