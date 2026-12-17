
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Main
{
    public class ScanEventModule
    {
        private readonly ScanEventService _scanEventService;

        public ScanEventModule(ScanEventService scanEventService)
        {
            _scanEventService = scanEventService;
        }

        public async Task RunAsync(
            CancellationToken cancellationToken = default)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("          SCAN EVENT MANAGEMENT");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("1. Record Scan Event");
                Console.WriteLine("2. View Shipment Scan History");
                Console.WriteLine("3. Confirm Shipment Delivery");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await RecordScanAsync(cancellationToken);
                            break;

                        case "2":
                            await ViewScanHistoryAsync(cancellationToken);
                            break;
                        case "3":
                            await ConfirmDeliveryAsync(cancellationToken);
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

        private async Task RecordScanAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine();
            Console.WriteLine("--- RECORD SCAN EVENT ---");

            Console.Write("Enter Shipment ID: ");

            if (!int.TryParse(Console.ReadLine(), out int shipmentId))
            {
                Console.WriteLine("Invalid shipment ID.");
                return;
            }

            Console.Write("Enter Hub ID: ");

            if (!int.TryParse(Console.ReadLine(), out int hubId))
            {
                Console.WriteLine("Invalid hub ID.");
                return;
            }

            Console.WriteLine("1. Arrival");
            Console.WriteLine("2. Departure");
            Console.Write("Select scan type: ");

            string? choice = Console.ReadLine();

            string scanType;

            if (choice == "1")
                scanType = "Arrival";
            else if (choice == "2")
                scanType = "Departure";
            else
            {
                Console.WriteLine("Invalid scan type.");
                return;
            }

            int scanId = await _scanEventService.RecordScanAsync(
                shipmentId,
                hubId,
                scanType,
                cancellationToken);

            Console.WriteLine();
            Console.WriteLine("Scan event recorded successfully!");
            Console.WriteLine($"Scan ID: {scanId}");
        }

        private async Task ViewScanHistoryAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("Enter Shipment ID: ");

            if (!int.TryParse(Console.ReadLine(), out int shipmentId))
            {
                Console.WriteLine("Invalid shipment ID.");
                return;
            }

            IReadOnlyList<ScanEvent> events =
                await _scanEventService.GetScanHistoryAsync(
                    shipmentId, cancellationToken);

            Console.WriteLine();
            Console.WriteLine("--------------- SCAN HISTORY ---------------");

            if (events.Count == 0)
            {
                Console.WriteLine("No scan events found.");
                return;
            }

            foreach (ScanEvent scanEvent in events)
            {
                Console.WriteLine(
                    $"Scan ID: {scanEvent.ScanId} | " +
                    $"Hub ID: {scanEvent.HubId} | " +
                    $"Type: {scanEvent.ScanType} | " +
                    $"Time: {scanEvent.ScanTime}");
            }

            Console.WriteLine("--------------------------------------------");
        }


        private async Task ConfirmDeliveryAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine();
            Console.WriteLine("--- CONFIRM SHIPMENT DELIVERY ---");

            Console.Write("Enter Shipment ID: ");

            if (!int.TryParse(Console.ReadLine(), out int shipmentId))
            {
                Console.WriteLine("Invalid shipment ID.");
                return;
            }

            await _scanEventService.MarkAsDeliveredAsync(
                shipmentId,
                cancellationToken);
        }

    }
}
