using Domain.Games;
using Domain.SystemRequirements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class SystemRequirementConfigurator : IEntityTypeConfiguration<SystemRequirement>
{
    public void Configure(EntityTypeBuilder<SystemRequirement> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new SystemRequirementId(x));

        builder.Property(x => x.RequirementType).IsRequired().HasMaxLength(20); // Minimum / Recommended
        builder.Property(x => x.OsVersion).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Processor).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Graphics).IsRequired().HasMaxLength(150);

        builder.Property(x => x.GameId).HasConversion(x => x.Value, x => new GameId(x));
        builder.HasOne(x => x.Game)
            .WithMany(x => x.SystemRequirements)
            .HasForeignKey(x => x.GameId)
            .HasConstraintName("fk_system_requirements_games_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}