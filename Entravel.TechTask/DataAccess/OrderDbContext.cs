using Entravel.TechTask.Domain;
using Microsoft.EntityFrameworkCore;

namespace Entravel.TechTask.DataAccess;

public sealed class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(order => order.Id);

            builder.Property(order => order.CustomerId)
                .HasMaxLength(100);

            builder.Property(order => order.TotalAmount)
                .HasPrecision(18, 2);

            builder.Property(order => order.Status)
                .HasConversion<string>();

            builder.HasMany(order => order.Items)
                .WithOne(item => item.Order)
                .HasForeignKey(item => item.OrderId);
        });

        modelBuilder.Entity<OrderItem>(builder =>
        {
            builder.HasKey(item => item.Id);

            builder.Property(item => item.ProductSku)
                .HasMaxLength(100);

            builder.Property(item => item.UnitPrice)
                .HasPrecision(18, 2);
        });

        modelBuilder.Entity<InventoryItem>(builder =>
        {
            builder.HasKey(item => item.Id);

            builder.HasIndex(item => item.ProductSku)
                .IsUnique();

            builder.Property(item => item.ProductSku)
                .HasMaxLength(100);
        });
    }
}