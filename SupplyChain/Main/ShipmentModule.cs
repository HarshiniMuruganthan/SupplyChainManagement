
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Main
{
    public class ShipmentModule
    {
        private readonly ShipmentService _shipmentService;

        public ShipmentModule(ShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        public async Task RunAsync()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("        SHIPMENT MANAGEMENT");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Create Shipment");
                Console.WriteLine("2. View All Shipments");
                Console.WriteLine("3. Search Shipment By ID");
                Console.WriteLine("4. Track Shipment By Tracking Number");
                Console.WriteLine("5. Update Shipment");
                Console.WriteLine("0. Back to Main Menu");
                Console.WriteLine("========================================");
                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await CreateShipmentAsync();
                            break;

                        case "2":
                            await ViewAllShipmentsAsync();
                            break;

                        case "3":
                            await SearchShipmentAsync();
                            break;

                        case "4":
                            await TrackShipmentAsync();
                            break;

                        case "5":
                            await UpdateShipmentAsync();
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

        // Create shipment
        private async Task CreateShipmentAsync()
        {
            Console.WriteLine("\n--- CREATE SHIPMENT ---");

            Console.Write("Enter Tracking Number: ");
            string? trackingNumber = Console.ReadLine();

            Console.Write("Enter Carrier ID: ");
            if (!int.TryParse(Console.ReadLine(), out int carrierId))
            {
                Console.WriteLine("Invalid carrier ID.");
                return;
            }

            Console.Write("Enter Origin Hub ID: ");
            if (!int.TryParse(Console.ReadLine(), out int originHubId))
            {
                Console.WriteLine("Invalid origin hub ID.");
                return;
            }

            Console.Write("Enter Destination Hub ID: ");
            if (!int.TryParse(Console.ReadLine(), out int destinationHubId))
            {
                Console.WriteLine("Invalid destination hub ID.");
                return;
            }

            Console.Write("Enter ETA (yyyy-MM-dd HH:mm): ");
            if (!DateTime.TryParse(
                Console.ReadLine(), out DateTime eta))
            {
                Console.WriteLine("Invalid ETA.");
                return;
            }

            Console.Write("Enter number of orders to include: ");
            if (!int.TryParse(Console.ReadLine(), out int orderCount) ||
                orderCount <= 0)
            {
                Console.WriteLine("Invalid order count.");
                return;
            }

            List<int> orderIds = new List<int>();

            for (int i = 0; i < orderCount; i++)
            {
                Console.Write($"Enter Order ID {i + 1}: ");

                if (!int.TryParse(Console.ReadLine(), out int orderId))
                {
                    Console.WriteLine("Invalid order ID.");
                    return;
                }

                orderIds.Add(orderId);
            }

            Shipment shipment = new Shipment
            {
                TrackingNumber = trackingNumber ?? "",
                CarrierId = carrierId,
                OriginHubId = originHubId,
                DestinationHubId = destinationHubId,
                ETA = eta
            };

            int shipmentId = await _shipmentService.CreateShipmentAsync(
                shipment, orderIds);

            Console.WriteLine("\nShipment created successfully!");
            Console.WriteLine($"Shipment ID: {shipmentId}");
            Console.WriteLine($"Tracking Number: {shipment.TrackingNumber}");
            Console.WriteLine($"Status: {shipment.Status}");
        }

        // View all shipments
        private async Task ViewAllShipmentsAsync()
        {
            Console.WriteLine("\n--- ALL SHIPMENTS ---");

            var shipments =
                await _shipmentService.GetAllShipmentsAsync();

            if (shipments.Count == 0)
            {
                Console.WriteLine("No shipments found.");
                return;
            }

            foreach (Shipment shipment in shipments)
            {
                DisplayShipment(shipment);
            }
        }

        // Search by ID
        private async Task SearchShipmentAsync()
        {
            Console.Write("\nEnter Shipment ID: ");

            if (!int.TryParse(Console.ReadLine(), out int shipmentId))
            {
                Console.WriteLine("Invalid shipment ID.");
                return;
            }

            Shipment? shipment =
                await _shipmentService.GetShipmentByIdAsync(shipmentId);

            if (shipment == null)
            {
                Console.WriteLine("Shipment not found.");
                return;
            }

            DisplayShipment(shipment);
        }

        // Track by tracking number
        private async Task TrackShipmentAsync()
        {
            Console.Write("\nEnter Tracking Number: ");

            string? trackingNumber = Console.ReadLine();

            Shipment? shipment =
                await _shipmentService.GetShipmentByTrackingNumberAsync(
                    trackingNumber ?? "");

            if (shipment == null)
            {
                Console.WriteLine("Shipment not found.");
                return;
            }

            Console.WriteLine("\n--- SHIPMENT TRACKING DETAILS ---");
            DisplayShipment(shipment);
        }

        // Update shipment
        private async Task UpdateShipmentAsync()
        {
            Console.Write("\nEnter Shipment ID to update: ");

            if (!int.TryParse(Console.ReadLine(), out int shipmentId))
            {
                Console.WriteLine("Invalid shipment ID.");
                return;
            }

            Shipment? existingShipment =
                await _shipmentService.GetShipmentByIdAsync(shipmentId);

            if (existingShipment == null)
            {
                Console.WriteLine("Shipment not found.");
                return;
            }

            Console.Write("Enter new Tracking Number: ");
            string? trackingNumber = Console.ReadLine();

            Console.Write("Enter new Carrier ID: ");
            if (!int.TryParse(Console.ReadLine(), out int carrierId))
            {
                Console.WriteLine("Invalid carrier ID.");
                return;
            }

            Console.Write("Enter new Origin Hub ID: ");
            if (!int.TryParse(Console.ReadLine(), out int originHubId))
            {
                Console.WriteLine("Invalid origin hub ID.");
                return;
            }

            Console.Write("Enter new Destination Hub ID: ");
            if (!int.TryParse(Console.ReadLine(), out int destinationHubId))
            {
                Console.WriteLine("Invalid destination hub ID.");
                return;
            }

            Console.Write("Enter new ETA (yyyy-MM-dd HH:mm): ");
            if (!DateTime.TryParse(
                Console.ReadLine(), out DateTime eta))
            {
                Console.WriteLine("Invalid ETA.");
                return;
            }

            existingShipment.TrackingNumber = trackingNumber ?? "";
            existingShipment.CarrierId = carrierId;
            existingShipment.OriginHubId = originHubId;
            existingShipment.DestinationHubId = destinationHubId;
            existingShipment.ETA = eta;

            bool updated =
                await _shipmentService.UpdateShipmentAsync(existingShipment);

            Console.WriteLine(updated
                ? "Shipment updated successfully."
                : "Shipment not found.");
        }

        // Display shipment
        private void DisplayShipment(Shipment shipment)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Shipment ID       : {shipment.ShipmentId}");
            Console.WriteLine($"Tracking Number   : {shipment.TrackingNumber}");
            Console.WriteLine($"Carrier ID        : {shipment.CarrierId}");
            Console.WriteLine($"Origin Hub ID     : {shipment.OriginHubId}");
            Console.WriteLine($"Destination Hub ID: {shipment.DestinationHubId}");
            Console.WriteLine($"Created At        : {shipment.CreatedAt}");
            Console.WriteLine($"Dispatch Time     : {shipment.DispatchTime}");
            Console.WriteLine($"ETA               : {shipment.ETA}");
            Console.WriteLine($"Delivered At      : {shipment.DeliveredAt}");
            Console.WriteLine($"Status            : {shipment.Status}");
            Console.WriteLine("----------------------------------------");
        }
    }
}
