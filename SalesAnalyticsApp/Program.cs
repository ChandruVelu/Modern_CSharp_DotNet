
using System;
using System.Collections.Generic;
using System.Linq;

namespace SalesAnalyticsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sample order data from the assignment
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            Console.WriteLine("========================================");
            Console.WriteLine("     E-COMMERCE SALES ANALYTICS ENGINE");
            Console.WriteLine("========================================");

            // 1. Total number of orders
            Console.WriteLine("\n1. TOTAL ORDERS");
            Console.WriteLine("----------------");

            Console.WriteLine($"Total Orders: {orders.Count}");

            // 2. Find delivered orders using Where()
            Console.WriteLine("\n2. DELIVERED ORDERS");
            Console.WriteLine("--------------------");

            var deliveredOrders = orders.Where(order => order.IsDelivered);

            Console.WriteLine(
                string.Join(Environment.NewLine,
                    deliveredOrders.Select(order =>
                        $"Order ID: {order.OrderId}, Customer: {order.CustomerName}, Amount: Rs. {order.TotalAmount:N2}")));

            // 3. Calculate total revenue using Sum()
            Console.WriteLine("\n3. TOTAL SALES REVENUE");
            Console.WriteLine("-----------------------");

            decimal totalRevenue = orders.Sum(order => order.TotalAmount);

            Console.WriteLine($"Total Revenue: Rs. {totalRevenue:N2}");

            // 4. Calculate average order value using Average()
            Console.WriteLine("\n4. AVERAGE ORDER VALUE");
            Console.WriteLine("----------------------");

            decimal averageOrderValue = orders.Average(order => order.TotalAmount);

            Console.WriteLine($"Average Order Value: Rs. {averageOrderValue:N2}");

            // 5. Group orders by category using GroupBy()
            Console.WriteLine("\n5. SALES BY CATEGORY");
            Console.WriteLine("---------------------");

            var categoryGroups = orders.GroupBy(order => order.Category);

            Console.WriteLine(
                string.Join(Environment.NewLine + Environment.NewLine,
                    categoryGroups.Select(group =>
                        $"Category: {group.Key}\n" +
                        $"Number of Orders: {group.Count()}\n" +
                        $"Category Revenue: Rs. {group.Sum(order => order.TotalAmount):N2}")));

            // 6. Sort orders by amount using OrderBy()
            Console.WriteLine("\n6. ORDERS SORTED BY AMOUNT");
            Console.WriteLine("--------------------------");

            var sortedOrders = orders.OrderBy(order => order.TotalAmount);

            Console.WriteLine(
                string.Join(Environment.NewLine,
                    sortedOrders.Select(order =>
                        $"Customer: {order.CustomerName}, Category: {order.Category}, Amount: Rs. {order.TotalAmount:N2}")));

            // 7. Extract customer information using Select()
            Console.WriteLine("\n7. CUSTOMER ORDER SUMMARY");
            Console.WriteLine("--------------------------");

            var customerSummary = orders.Select(order => new
            {
                order.CustomerName,
                order.TotalAmount
            });

            Console.WriteLine(
                string.Join(Environment.NewLine,
                    customerSummary.Select(customer =>
                        $"Customer: {customer.CustomerName}, Amount: Rs. {customer.TotalAmount:N2}")));

            // 8. Find the highest-value order
            Console.WriteLine("\n8. HIGHEST VALUE ORDER");
            Console.WriteLine("----------------------");

            var highestOrder = orders.OrderByDescending(
                order => order.TotalAmount).First();

            Console.WriteLine($"Customer: {highestOrder.CustomerName}");
            Console.WriteLine($"Order ID: {highestOrder.OrderId}");
            Console.WriteLine($"Amount: Rs. {highestOrder.TotalAmount:N2}");

            // 9. Find the lowest-value order
            Console.WriteLine("\n9. LOWEST VALUE ORDER");
            Console.WriteLine("---------------------");

            var lowestOrder = orders.OrderBy(
                order => order.TotalAmount).First();

            Console.WriteLine($"Customer: {lowestOrder.CustomerName}");
            Console.WriteLine($"Order ID: {lowestOrder.OrderId}");
            Console.WriteLine($"Amount: Rs. {lowestOrder.TotalAmount:N2}");

            // 10. Count delivered and pending orders
            Console.WriteLine("\n10. ORDER DELIVERY SUMMARY");
            Console.WriteLine("---------------------------");

            int deliveredCount = orders.Count(order => order.IsDelivered);
            int pendingCount = orders.Count(order => !order.IsDelivered);

            Console.WriteLine($"Delivered Orders: {deliveredCount}");
            Console.WriteLine($"Pending Orders: {pendingCount}");

            // 11. Calculate delivered order revenue
            Console.WriteLine("\n11. DELIVERED ORDER REVENUE");
            Console.WriteLine("---------------------------");

            decimal deliveredRevenue = orders
                .Where(order => order.IsDelivered)
                .Sum(order => order.TotalAmount);

            Console.WriteLine($"Delivered Revenue: Rs. {deliveredRevenue:N2}");

            Console.WriteLine("\n========================================");
            Console.WriteLine("       ANALYTICS COMPLETED SUCCESSFULLY");
            Console.WriteLine("========================================");

            Console.ReadKey();
        }
    }
}
