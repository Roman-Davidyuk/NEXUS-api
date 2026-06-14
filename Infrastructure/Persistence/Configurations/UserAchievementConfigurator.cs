using Domain.Achievements;
using Domain.UserAchievements;
using Domain.Users;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class UserAchievementConfigurator : IEntityTypeConfiguration<UserAchievement>
{
    public void Configure(EntityTypeBuilder<UserAchievement> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new UserAchievementId(x));

        builder.Property(x => x.UnlockedAt).HasConversion(new DateTimeUtcConverter());

        builder.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne(x => x.User)
            .WithMany(x => x.Achievements)
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_user_achievements_users_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.AchievementId).HasConversion(x => x.Value, x => new AchievementId(x));
        builder.HasOne(x => x.Achievement)
            .WithMany(x => x.UserAchievements)
            .HasForeignKey(x => x.AchievementId)
            .HasConstraintName("fk_user_achievements_achievements_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}