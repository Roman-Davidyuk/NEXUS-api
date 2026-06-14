using Domain.ChatParticipants;
using Domain.Chats;
using Domain.Messages;
using Domain.Users;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ChatParticipantConfigurator : IEntityTypeConfiguration<ChatParticipant>
{
    public void Configure(EntityTypeBuilder<ChatParticipant> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new ChatParticipantId(x));

        builder.Property(x => x.JoinedAt).HasConversion(new DateTimeUtcConverter());

        builder.Property(x => x.ChatId).HasConversion(x => x.Value, x => new ChatId(x));
        builder.HasOne(x => x.Chat)
            .WithMany(x => x.Participants)
            .HasForeignKey(x => x.ChatId)
            .HasConstraintName("fk_chat_participants_chats_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.UserId).HasConversion(x => x.Value, x => new UserId(x));
        builder.HasOne(x => x.User)
            .WithMany(x => x.ChatParticipations)
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_chat_participants_users_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.LastReadMessageId)
            .HasConversion(
                x => x.Value, 
                x => new MessageId(x))
            .IsRequired(false);
            
        builder.HasOne(x => x.LastReadMessage)
            .WithMany()
            .HasForeignKey(x => x.LastReadMessageId)
            .HasConstraintName("fk_chat_participants_messages_last_read_id")
            .OnDelete(DeleteBehavior.SetNull); // Якщо повідомлення видаляють, скидаємо в null
    }
}