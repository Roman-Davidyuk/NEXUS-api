using Domain.Chats;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ChatConfigurator : IEntityTypeConfiguration<Chat>
{
    public void Configure(EntityTypeBuilder<Chat> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new ChatId(x));
        
        builder.Property(x => x.Type).IsRequired().HasMaxLength(30); // Direct, Group
        builder.Property(x => x.CreatedAt).HasConversion(new DateTimeUtcConverter());
    }
}