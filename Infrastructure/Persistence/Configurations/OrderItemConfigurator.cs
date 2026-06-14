using Domain.Games;
using Domain.OrderItems;
using Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class OrderItemConfigurator : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new OrderItemId(x));

        builder.Property(x => x.PriceAtPurchase).HasPrecision(18, 2);

        builder.Property(x => x.OrderId).HasConversion(x => x.Value, x => new OrderId(x));
        builder.HasOne(x => x.Order)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.OrderId)
            .HasConstraintName("fk_order_items_orders_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.GameId).HasConversion(x => x.Value, x => new GameId(x));
        builder.HasOne(x => x.Game)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.GameId)
            .HasConstraintName("fk_order_items_games_id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}