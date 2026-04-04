using System;
using System.Collections.Generic;
using System.Text;
using TechMart.Domain.Entities;

namespace TechMart.DataAccess.Interfaces
{
    public interface ICartRepo
    {
        Task<IEnumerable<CartItem>> GetCartItemsAsync(string cartSessionId);
        Task<CartItem?> GetCartItemAsync(string cartSessionId, int productId);
        Task AddItemAsync(CartItem item);
        Task UpdateItemAsync(CartItem item);
        Task RemoveItemAsync(CartItem item);
        Task ClearCartAsync(string cartSessionId);
    }
}
