using System;
using System.Collections.Generic;
using System.Text;
using TechMart.Domain.Entities;

namespace TechMart.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; }=string.Empty;
        public string Status { get; set; } = "Pending";
        public ICollection<OrderItem> OrderItems { get; set;} = new List<OrderItem>();
    }
}
