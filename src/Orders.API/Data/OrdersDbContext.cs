using Microsoft.EntityFrameworkCore;
using Orders.API.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Orders.API.Data;

public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.ProductName).IsRequired().HasMaxLength(200);
            e.Property(o => o.UnitPrice).HasColumnType("decimal(18,2)");
            e.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        });
    }
}