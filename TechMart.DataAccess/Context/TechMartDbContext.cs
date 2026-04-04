using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TechMart.Domain.Entities;

namespace TechMart.DataAccess.Context
{
    public class TechMartDbContext: DbContext
    {
        public TechMartDbContext(DbContextOptions<TechMartDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure entity properties and relationships here if needed
            modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop Pro X", Description = "16GB RAM, 512GB SSD", Price = 1200.00m, StockQuantity = 10, ImageUrl = "https://placehold.co/200x200?text=Laptop" },
            new Product { Id = 2, Name = "Wireless Mouse", Description = "Ergonomic design, long battery", Price = 45.50m, StockQuantity = 50, ImageUrl = "https://placehold.co/200x200?text=Mouse" },
            new Product { Id = 3, Name = "Mechanical Keyboard", Description = "RGB backlighting, tactile switches", Price = 89.99m, StockQuantity = 20, ImageUrl = "https://placehold.co/200x200?text=Keyboard" },
            new Product { Id = 4, Name = "27-inch 4K Monitor", Description = "Ultra HD, IPS panel", Price = 350.00m, StockQuantity = 15, ImageUrl = "https://placehold.co/200x200?text=Monitor" },
            new Product { Id = 5, Name = "Noise Cancelling Headphones", Description = "Over-ear, 30hr battery", Price = 199.99m, StockQuantity = 30, ImageUrl = "https://placehold.co/200x200?text=Headphones" }
            );

            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);
        }

    }
}
