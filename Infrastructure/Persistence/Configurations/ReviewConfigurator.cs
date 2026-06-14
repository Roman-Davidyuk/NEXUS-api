using Domain.Games;
using Domain.Reviews;
using Domain.Users;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ReviewConfigurator : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new ReviewId(x));

        builder.Property(x => x.Content).IsRequired().HasMaxLength(3000);
        builder.Property(x => x.IsRecommended).IsRequired();
        
        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter());
        builder.Property(x => x.UpdatedAt).HasConversion(new DateTimeUtcConverter());

        builder.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne(x => x.User)
            .WithMany(x => x.Reviews)
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_reviews_users_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.GameId).HasConversion(x => x.Value, x => new GameId(x));
        builder.HasOne(x => x.Game)
            .WithMany(x => x.Reviews)
            .HasForeignKey(x => x.GameId)
            .HasConstraintName("fk_reviews_games_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}