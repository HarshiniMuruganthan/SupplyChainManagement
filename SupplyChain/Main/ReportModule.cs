
using SupplyChain.Services;

namespace SupplyChain.Main
{
    public class ReportModule
    {
        private readonly ReportService _reportService;

        public ReportModule(ReportService reportService)
        {
            _reportService = reportService;
        }

        public async Task RunAsync()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("          SUPPLY CHAIN REPORTS");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Carrier Delivery Performance");
                Console.WriteLine("2. Average Transit Time by Route");
                Console.WriteLine("3. Exception Summary by Type");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await DisplayCarrierReportAsync();
                            break;

                        case "2":
                            await DisplayRouteReportAsync();
                            break;

                        case "3":
                            await DisplayExceptionReportAsync();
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
                    Console.WriteLine($"Report Error: {ex.Message}");
                }
            }
        }

        // 1. Carrier delivery performance
        private async Task DisplayCarrierReportAsync()
        {
            var reports =
                await _reportService.GetCarrierDeliveryPerformanceAsync();

            Console.WriteLine();
            Console.WriteLine("========== CARRIER DELIVERY PERFORMANCE ==========");

            if (reports.Count == 0)
            {
                Console.WriteLine("No carrier records found.");
                return;
            }

            Console.WriteLine(
                "{0,-8} {1,-20} {2,-12} {3,-10} {4,-10} {5,-12}",
                "ID", "Carrier", "Delivered", "On-Time",
                "Late", "On-Time %");

            foreach (var report in reports)
            {
                Console.WriteLine(
                    "{0,-8} {1,-20} {2,-12} {3,-10} {4,-10} {5,-12:F2}",
                    report.CarrierId,
                    report.CarrierName,
                    report.TotalDeliveredShipments,
                    report.OnTimeDeliveries,
                    report.LateDeliveries,
                    report.OnTimeDeliveryPercentage);
            }
        }

        // 2. Average transit time by route
        private async Task DisplayRouteReportAsync()
        {
            var reports =
                await _reportService.GetAverageTransitTimeByRouteAsync();

            Console.WriteLine();
            Console.WriteLine("========== AVERAGE TRANSIT TIME BY ROUTE ==========");

            if (reports.Count == 0)
            {
                Console.WriteLine("No delivered shipment records found.");
                return;
            }

            Console.WriteLine(
                "{0,-15} {1,-20} {2,-15} {3,-20} {4,-12} {5,-15}",
                "Origin ID", "Origin Hub", "Destination ID",
                "Destination Hub", "Delivered", "Average Hours");

            foreach (var report in reports)
            {
                Console.WriteLine(
                    "{0,-15} {1,-20} {2,-15} {3,-20} {4,-12} {5,-15:F2}",
                    report.OriginHubId,
                    report.OriginHub,
                    report.DestinationHubId,
                    report.DestinationHub,
                    report.TotalDeliveredShipments,
                    report.AverageTransitHours);
            }
        }

        // 3. Exception summary by type
        private async Task DisplayExceptionReportAsync()
        {
            var reports =
                await _reportService.GetExceptionSummaryByTypeAsync();

            Console.WriteLine();
            Console.WriteLine("========== EXCEPTION SUMMARY BY TYPE ==========");

            if (reports.Count == 0)
            {
                Console.WriteLine("No exception records found.");
                return;
            }

            Console.WriteLine(
                "{0,-20} {1,-15} {2,-15} {3,-15}",
                "Exception Type", "Total", "Open", "Resolved");

            foreach (var report in reports)
            {
                Console.WriteLine(
                    "{0,-20} {1,-15} {2,-15} {3,-15}",
                    report.ExceptionType,
                    report.TotalExceptions,
                    report.OpenExceptions,
                    report.ResolvedExceptions);
            }
        }
    }
}
