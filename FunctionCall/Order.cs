using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace FunctionCall
{
    internal class Order
    {
        public Order()
        {
        }

        [Description("Gets the status of an order based on the provided order ID.")]
        public string GetOrderStatus([Description("The ID of the order to check.")] string orderId)
        {
            // Simulate fetching order status from a database or API
            // For demonstration purposes, we'll return a hardcoded status
            return $"The status of order {orderId} is: {orderDatabase[orderId]}.";
        }

        [Description("Gets the list of all orders.")]
        public Dictionary<string, string> GetAllOrders()
        {
            // Simulate fetching all orders from a database or API
            // For demonstration purposes, we'll return a hardcoded list of orders
            return orderDatabase;
        }


        private Dictionary<string, string> orderDatabase = new Dictionary<string, string>
        {
            { "12345", "Shipped" },
            { "67890", "Processing" },
            { "54321", "Delivered" }
        };
    }
}
