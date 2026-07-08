using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace CustomContextProvider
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

        [Description("Deletes the order from the database")]
        public bool DeleteOrder([Description("The ID of the order to delete.")] string orderId)
        {
            return orderDatabase.Remove(orderId);
        }


        private Dictionary<string, string> orderDatabase = new Dictionary<string, string>
        {
            { "12345", "Ordered" },
            { "578961", "Payment Pending" },
            { "09876", "Pyament Received" },
            { "67890", "Processing" },
            { "54321", "Delivered" }
        };
    }
}
