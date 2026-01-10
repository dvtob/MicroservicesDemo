using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderService.Domain.Models;

namespace OrderService.Infrastructure.AppDbContext.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<OrderResponse>
    {
        public void Configure(EntityTypeBuilder<OrderResponse> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(p => p.OrderId);
            builder.Property(p => p.OrderId).HasColumnName("OrderId");

            builder.Property(p => p.UserId).HasColumnName("UserId");
            builder.Property(p => p.OrderDate).HasColumnName("OrderDate");
            builder.Property(p => p.Status).HasColumnName("Status");
            builder.Property(p => p.TotalAmount).HasColumnName("TotalAmount");
            builder.Property(p => p.CreatedAt).HasColumnName("CreatedAt");
        }
    }
}