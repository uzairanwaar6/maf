using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Workflow
{
    internal class Order
    {
        public Order()
        {
        }

        public string OrderNumber { get; set; }
        public string Status { get; set; }
        public bool IsValid { get; set; }

        [Description("Gets the status of an order based on the provided order ID.")]
        public string GetOrderStatus([Description("The ID of the order to check.")] string orderId)
        {
            // Simulate fetching order status from a database or API
            // For demonstration purposes, we'll return a hardcoded status
            var order = orderDatabase.FirstOrDefault(o => o.OrderNumber == orderId);
            return order != null ? $"The status of order {orderId} is: {order.Status}." : $"Order {orderId} not found.";
        }

        [Description("Gets the list of all orders.")]
        public List<Order> GetAllOrders()
        {
            // Simulate fetching all orders from a database or API
            // For demonstration purposes, we'll return a hardcoded list of orders
            return orderDatabase;
        }

        [Description("Deletes the order from the database")]
        public bool DeleteOrder([Description("The ID of the order to delete.")] string orderId)
        {
            var order = orderDatabase.FirstOrDefault(o => o.OrderNumber == orderId);
            return order != null && orderDatabase.Remove(order);
        }


        private static List<Order> orderDatabase = new List<Order>
        {
            new Order { OrderNumber = "12345", Status = "Ordered", IsValid = true },
            new Order { OrderNumber = "578961", Status = "Payment Pending", IsValid = true },
            new Order { OrderNumber = "09876", Status = "Payment Received", IsValid = true },
            new Order { OrderNumber = "67890", Status = "Processing", IsValid = true },
            new Order { OrderNumber = "54321", Status = "Delivered", IsValid = true }
        };
    }
}
