using System;
using System.Collections.Generic;
using System.Text;
using TechMart.BusinessLogic.Interfaces;
using TechMart.BusinessLogic.Services;
using TechMart.DataAccess.Interfaces;
using TechMart.Domain.Entities;

namespace TechMart.BusinessLogic.Services
{
    public class CartService:ICartService
    {
        private readonly ICartRepo _cartRepo;
        public CartService(ICartRepo cartRepo)
        {
            _cartRepo = cartRepo;
        }
        public async Task<IEnumerable<CartItem>> GetCartItemsAsync(string cartSessionId)
        {
            return await _cartRepo.GetCartItemsAsync(cartSessionId);
        }
        public async Task AddToCartAsync(string cartSessionId, int productId, int quantity)
        {
            var existingItem = await _cartRepo.GetCartItemAsync(cartSessionId, productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                await _cartRepo.UpdateItemAsync(existingItem);
            }
            else
            {
                var newItem = new CartItem
                {
                    CartSessionId = cartSessionId,
                    ProductId = productId,
                    Quantity = quantity
                };
                await _cartRepo.AddItemAsync(newItem);
            }
        }
        public async Task UpdateQuantityAsync(string cartSessionId, int productId, int quantity)
        {
            var existingItem = await _cartRepo.GetCartItemAsync(cartSessionId, productId);
            if (existingItem != null)
            {
                if (quantity <= 0)
                {
                    await _cartRepo.RemoveItemAsync(existingItem);
                }
                else
                {
                    existingItem.Quantity = quantity;
                    await _cartRepo.UpdateItemAsync(existingItem);
                }
            }
        }
        public async Task RemoveFromCartAsync(string cartSessionId, int productId)
        {
            var existingItem = await _cartRepo.GetCartItemAsync(cartSessionId, productId);
            if (existingItem != null)
            {
                await _cartRepo.RemoveItemAsync(existingItem);
            }
        }
        public async Task ClearCartAsync(string cartSessionId)
        {
            await _cartRepo.ClearCartAsync(cartSessionId);
        }
        public async Task<decimal> GetCartTotalAsync(string cartSessionId)
        {
            var items = await _cartRepo.GetCartItemsAsync(cartSessionId);
            decimal total = 0;
            foreach (var item in items)
            {
                total += item.Quantity * item.Product.Price;
            }
            return total;
        }
    }
}
