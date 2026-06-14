using Domain.Studios;
using Domain.Users;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class StudioConfigurator : IEntityTypeConfiguration<Studio>
{
    public void Configure(EntityTypeBuilder<Studio> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new StudioId(x));

        builder.Property(x => x.Title).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter());

        builder.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne(x => x.User)
            .WithMany(x => x.Studios)
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_studios_users_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}