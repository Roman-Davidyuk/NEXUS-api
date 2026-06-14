using Domain.Chats;
using Domain.Messages;
using Domain.Users;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class MessageConfigurator : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new MessageId(x));

        builder.Property(x => x.Content).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.SentAt).HasConversion(new DateTimeUtcConverter());

        builder.Property(x => x.ChatId).HasConversion(x => x.Value, x => new ChatId(x));
        builder.HasOne(x => x.Chat)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.ChatId)
            .HasConstraintName("fk_messages_chats_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne(x => x.User)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_messages_users_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}