
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Main
{
    public class OrderModule
    {
        private readonly OrderService _orderService;

        public OrderModule(OrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task RunAsync()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("          ORDER MANAGEMENT");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Order");
                Console.WriteLine("2. View All Orders");
                Console.WriteLine("3. Search Order By ID");
                Console.WriteLine("4. Update Order");
                Console.WriteLine("5. Delete Order");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("========================================");
                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await AddOrderAsync();
                            break;

                        case "2":
                            await ViewAllOrdersAsync();
                            break;

                        case "3":
                            await SearchOrderAsync();
                            break;

                        case "4":
                            await UpdateOrderAsync();
                            break;

                        case "5":
                            await DeleteOrderAsync();
                            break;

                        case "0":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        // Add order
        private async Task AddOrderAsync()
        {
            Console.WriteLine("\n--- ADD ORDER ---");

            Console.Write("Enter Customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid customer ID.");
                return;
            }

            Console.Write("Enter Weight (kg): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal weight))
            {
                Console.WriteLine("Invalid weight.");
                return;
            }

            Console.Write("Is this a fragile order? (Y/N): ");
            string? fragileInput = Console.ReadLine()?.Trim().ToUpper();

            if (fragileInput != "Y" && fragileInput != "N")
            {
                Console.WriteLine("Please enter Y or N.");
                return;
            }

            bool isFragile = fragileInput == "Y";

            Order order = new Order
            {
                CustomerId = customerId,
                Weight = weight,
                IsFragile = isFragile
            };

            int orderId = await _orderService.AddOrderAsync(order);

            Console.WriteLine("\nOrder added successfully!");
            Console.WriteLine($"Generated Order ID: {orderId}");
            Console.WriteLine($"Order Date: {order.OrderDate}");
            Console.WriteLine($"Weight: {order.Weight} kg");
            Console.WriteLine($"Fragile: {order.IsFragile}");
            Console.WriteLine($"Freight Charge: ₹{order.FreightCharge}");
        }

        // View all orders
        private async Task ViewAllOrdersAsync()
        {
            Console.WriteLine("\n--- ALL ORDERS ---");

            var orders = await _orderService.GetAllOrdersAsync();

            if (orders.Count == 0)
            {
                Console.WriteLine("No orders found.");
                return;
            }

            foreach (Order order in orders)
            {
                DisplayOrder(order);
            }
        }

        // Search order
        private async Task SearchOrderAsync()
        {
            Console.Write("\nEnter Order ID: ");

            if (!int.TryParse(Console.ReadLine(), out int orderId))
            {
                Console.WriteLine("Invalid order ID.");
                return;
            }

            Order? order = await _orderService.GetOrderByIdAsync(orderId);

            if (order == null)
            {
                Console.WriteLine("Order not found.");
                return;
            }

            DisplayOrder(order);
        }

        // Update order
        private async Task UpdateOrderAsync()
        {
            Console.Write("\nEnter Order ID to update: ");

            if (!int.TryParse(Console.ReadLine(), out int orderId))
            {
                Console.WriteLine("Invalid order ID.");
                return;
            }

            Order? existingOrder =
                await _orderService.GetOrderByIdAsync(orderId);

            if (existingOrder == null)
            {
                Console.WriteLine("Order not found.");
                return;
            }

            Console.Write("Enter new Customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid customer ID.");
                return;
            }

            Console.Write("Enter new Weight (kg): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal weight))
            {
                Console.WriteLine("Invalid weight.");
                return;
            }

            Console.Write("Is this a fragile order? (Y/N): ");
            string? fragileInput = Console.ReadLine()?.Trim().ToUpper();

            if (fragileInput != "Y" && fragileInput != "N")
            {
                Console.WriteLine("Please enter Y or N.");
                return;
            }

            existingOrder.CustomerId = customerId;
            existingOrder.Weight = weight;
            existingOrder.IsFragile = fragileInput == "Y";

            bool updated =
                await _orderService.UpdateOrderAsync(existingOrder);

            Console.WriteLine(updated
                ? "Order updated successfully."
                : "Order not found.");
        }

        // Delete order
        private async Task DeleteOrderAsync()
        {
            Console.Write("\nEnter Order ID to delete: ");

            if (!int.TryParse(Console.ReadLine(), out int orderId))
            {
                Console.WriteLine("Invalid order ID.");
                return;
            }

            bool deleted =
                await _orderService.DeleteOrderAsync(orderId);

            Console.WriteLine(deleted
                ? "Order deleted successfully."
                : "Order not found.");
        }

        // Display order details
        private void DisplayOrder(Order order)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Order ID       : {order.OrderId}");
            Console.WriteLine($"Customer ID    : {order.CustomerId}");
            Console.WriteLine($"Order Date     : {order.OrderDate}");
            Console.WriteLine($"Weight         : {order.Weight} kg");
            Console.WriteLine($"Fragile        : {order.IsFragile}");
            Console.WriteLine($"Freight Charge : ₹{order.FreightCharge}");
            Console.WriteLine("----------------------------------------");
        }
    }
}
