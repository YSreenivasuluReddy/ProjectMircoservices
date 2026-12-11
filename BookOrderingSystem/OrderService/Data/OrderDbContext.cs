using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Data
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(
            DbContextOptions<OrderDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(x => x.OrderId);

                entity.Property(x => x.TotalAmount)
                      .HasPrecision(18, 2);

                entity.Property(x => x.OrderStatus)
                      .HasMaxLength(30);

                entity.Property(x => x.PaymentStatus)
                      .HasMaxLength(30);

                entity.HasMany(x => x.OrderItems)
                      .WithOne(x => x.Order)
                      .HasForeignKey(x => x.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(x => x.OrderItemId);

                entity.Property(x => x.BookTitle)
                      .HasMaxLength(150);

                entity.Property(x => x.UnitPrice)
                      .HasPrecision(18, 2);

                entity.Property(x => x.SubTotal)
                      .HasPrecision(18, 2);
            });
        }
    }
}