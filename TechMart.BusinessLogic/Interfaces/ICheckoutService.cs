using System;
using System.Collections.Generic;
using System.Text;
using TechMart.Domain.Entities;

namespace TechMart.BusinessLogic.Interfaces
{
    public class CheckoutSummary
    {
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Shipping { get; set; }
        public decimal TotalAmount { get; set; }
    }
    public interface ICheckoutService
    {
        Task<CheckoutSummary> GetCheckoutSummaryAsync(string sessionId);
        Task<Order> PlaceOrderAsync(string sessionId, string shippingAddress);
    }
}
