using Domain.Achievements;
using Domain.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AchievementConfigurator : IEntityTypeConfiguration<Achievement>
{
    public void Configure(EntityTypeBuilder<Achievement> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new AchievementId(x));

        builder.Property(x => x.Title).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).IsRequired().HasMaxLength(500);
        builder.Property(x => x.IconUrl).HasMaxLength(500);

        builder.Property(x => x.GameId).HasConversion(x => x.Value, x => new GameId(x));
        builder.HasOne(x => x.Game)
            .WithMany(x => x.Achievements)
            .HasForeignKey(x => x.GameId)
            .HasConstraintName("fk_achievements_games_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}