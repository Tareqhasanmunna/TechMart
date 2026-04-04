using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TechMart.DataAccess.Context;
using TechMart.DataAccess.Interfaces;
using TechMart.Domain.Entities;

namespace TechMart.DataAccess.Repositories
{
    public class CartRepo : ICartRepo
    {
        private readonly TechMartDbContext _context;
        public CartRepo(TechMartDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<CartItem>> GetCartItemsAsync(string cartSessionId)
        {
            return await _context.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.CartSessionId == cartSessionId)
                .ToListAsync();
        }
        public async Task<CartItem?> GetCartItemAsync(string cartSessionId, int productId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartSessionId == cartSessionId && ci.ProductId == productId);
        }
        public async Task AddItemAsync(CartItem item)
        {
            _context.CartItems.Add(item);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateItemAsync(CartItem item)
        {
            _context.CartItems.Update(item);
            await _context.SaveChangesAsync();
        }
        public async Task RemoveItemAsync(CartItem item)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }
        public async Task ClearCartAsync(string cartSessionId)
        {
            var items = _context.CartItems.Where(ci => ci.CartSessionId == cartSessionId);
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }
}