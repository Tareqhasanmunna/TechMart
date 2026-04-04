using System;
using System.Collections.Generic;
using System.Text;
using TechMart.Domain.Entities;

namespace TechMart.BusinessLogic.Interfaces
{
    public interface ICartService
    {
        Task<IEnumerable<CartItem>> GetCartItemsAsync(string cartSessionId);
        Task AddToCartAsync(string cartSessionId, int productId, int quantity);
        Task UpdateQuantityAsync(string cartSessionId, int productId, int quantity);
        Task RemoveFromCartAsync(string cartSessionId, int productId);
        Task ClearCartAsync(string cartSessionId);
        Task<decimal> GetCartTotalAsync(string cartSessionId);

    }
}
