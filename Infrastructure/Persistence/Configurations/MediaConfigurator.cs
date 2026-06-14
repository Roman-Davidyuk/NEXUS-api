using Domain.Games;
using Domain.Medias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class MediaConfigurator : IEntityTypeConfiguration<Media>
{
    public void Configure(EntityTypeBuilder<Media> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new MediaId(x));

        builder.Property(x => x.MediaType).IsRequired().HasMaxLength(30); // Screenshot, Video
        builder.Property(x => x.Url).IsRequired().HasMaxLength(500);

        builder.Property(x => x.GameId).HasConversion(x => x.Value, x => new GameId(x));
        builder.HasOne(x => x.Game)
            .WithMany(x => x.Medias)
            .HasForeignKey(x => x.GameId)
            .HasConstraintName("fk_medias_games_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}