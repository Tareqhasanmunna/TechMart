using System;
using System.Collections.Generic;
using System.Text;
using TechMart.BusinessLogic.Interfaces;
using TechMart.DataAccess.Interfaces;
using TechMart.Domain.Entities;

namespace TechMart.BusinessLogic.Services
{
    public class CheckoutService: ICheckoutService
    {
        private readonly ICartRepo _cartRepo;
        private readonly IOrderRepo _orderRepo;
        private readonly IProductRepo _productRepo;

        private const decimal TaxRate = 0.10m;
        private const decimal ShippingCost = 15.00m;

        public CheckoutService(ICartRepo cartRepo, IOrderRepo orderRepo, IProductRepo productRepo)
        {
            _cartRepo = cartRepo;
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }
        public async Task<CheckoutSummary> GetCheckoutSummaryAsync(string sessionId)
        {
            var cartItems = await _cartRepo.GetCartItemsAsync(sessionId);
            var subtotal = cartItems.Sum(item => item.Product.Price * item.Quantity);
            var tax = subtotal * TaxRate;
            var shipping = cartItems.Any() ? ShippingCost : 0; // No shipping if cart is empty

            return new CheckoutSummary
            {
                Subtotal = subtotal,
                Tax = tax,
                Shipping = shipping,
                TotalAmount = subtotal + tax + shipping
            };
        }
        public async Task<Order> PlaceOrderAsync(string sessionId, string shippingAddress)
        {
            // 1. Get the cart items
            var cartItems = await _cartRepo.GetCartItemsAsync(sessionId);
            var itemsList = cartItems.ToList();

            if (!itemsList.Any())
            {
                throw new InvalidOperationException("Cannot place an order with an empty cart.");
            }

            // 2. Calculate the final totals
            var summary = await GetCheckoutSummaryAsync(sessionId);

            // 3. Create the Order entity
            var order = new Order
            {
                OrderDate = DateTime.Now,
                TotalAmount = summary.TotalAmount,
                ShippingAddress = shippingAddress,
                Status = "Processing"
            };

            // 4. Create OrderItems and Reduce Stock
            foreach (var cartItem in itemsList)
            {
                // Optional: Check if enough stock exists before purchasing
                if (cartItem.Product.StockQuantity < cartItem.Quantity)
                {
                    throw new InvalidOperationException($"Not enough stock for {cartItem.Product.Name}. Only {cartItem.Product.StockQuantity} left.");
                }

                // Map CartItem to OrderItem
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.Product.Price // Freeze the price!
                });

                // Reduce the product's stock and update the database
                cartItem.Product.StockQuantity -= cartItem.Quantity;
                await _productRepo.UpdateProductAsync(cartItem.Product);
            }

            // 5. Save the Order to the database
            var createdOrder = await _orderRepo.CreateOrderAsync(order);

            // 6. Clear the user's cart
            await _cartRepo.ClearCartAsync(sessionId);

            return createdOrder;
        }
    }
}
