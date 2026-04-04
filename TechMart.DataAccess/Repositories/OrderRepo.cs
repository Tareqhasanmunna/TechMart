using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TechMart.DataAccess.Context;
using TechMart.DataAccess.Interfaces;
using TechMart.Domain.Entities;

namespace TechMart.DataAccess.Repositories
{
    public class OrderRepo: IOrderRepo
    {
        private readonly TechMartDbContext _context;
        public OrderRepo(TechMartDbContext context)
        {
            _context = context;
        }
        public async Task<Order> CreateOrderAsync(Order order) 
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }
        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            // We use Include to eagerly load the items and their associated products
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
