using System;
using System.Collections.Generic;

namespace Shared
{
    public class OrderConfirmed
    {
        public Guid OrderId { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }

    public class OrderItem
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
