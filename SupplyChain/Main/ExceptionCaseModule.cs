
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Main
{
    public class ExceptionCaseModule
    {
        private readonly ExceptionCaseService _exceptionService;

        public ExceptionCaseModule(
            ExceptionCaseService exceptionService)
        {
            _exceptionService = exceptionService;
        }

        public async Task RunAsync(
            CancellationToken cancellationToken = default)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("        EXCEPTION MANAGEMENT");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine("1. Open Exception");
                Console.WriteLine("2. View All Exceptions");
                Console.WriteLine("3. View Exceptions By Shipment");
                Console.WriteLine("4. Search Exception By ID");
                Console.WriteLine("5. Resolve Exception");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await OpenExceptionAsync(cancellationToken);
                            break;

                        case "2":
                            await ViewAllExceptionsAsync(cancellationToken);
                            break;

                        case "3":
                            await ViewByShipmentAsync(cancellationToken);
                            break;

                        case "4":
                            await SearchByIdAsync(cancellationToken);
                            break;

                        case "5":
                            await ResolveExceptionAsync(cancellationToken);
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

        private async Task OpenExceptionAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("Enter Shipment ID: ");

            if (!int.TryParse(Console.ReadLine(), out int shipmentId))
            {
                Console.WriteLine("Invalid shipment ID.");
                return;
            }

            Console.Write("Enter Exception Type: ");
            string? exceptionType = Console.ReadLine();

            Console.Write("Enter Description: ");
            string? description = Console.ReadLine();

            int exceptionId =
                await _exceptionService.OpenExceptionAsync(
                    shipmentId,
                    exceptionType ?? "",
                    description,
                    cancellationToken);

            Console.WriteLine(
                $"Exception opened successfully. Exception ID: {exceptionId}");
        }

        private async Task ViewAllExceptionsAsync(
            CancellationToken cancellationToken)
        {
            IReadOnlyList<ExceptionCase> exceptions =
                await _exceptionService.GetAllExceptionsAsync(
                    cancellationToken);

            DisplayExceptions(exceptions);
        }

        private async Task ViewByShipmentAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("Enter Shipment ID: ");

            if (!int.TryParse(Console.ReadLine(), out int shipmentId))
            {
                Console.WriteLine("Invalid shipment ID.");
                return;
            }

            IReadOnlyList<ExceptionCase> exceptions =
                await _exceptionService.GetExceptionsByShipmentAsync(
                    shipmentId, cancellationToken);

            DisplayExceptions(exceptions);
        }

        private async Task SearchByIdAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("Enter Exception ID: ");

            if (!int.TryParse(Console.ReadLine(), out int exceptionId))
            {
                Console.WriteLine("Invalid exception ID.");
                return;
            }

            ExceptionCase? exception =
                await _exceptionService.GetExceptionByIdAsync(
                    exceptionId, cancellationToken);

            if (exception == null)
            {
                Console.WriteLine("Exception not found.");
                return;
            }

            DisplayException(exception);
        }

        private async Task ResolveExceptionAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("Enter Exception ID: ");

            if (!int.TryParse(Console.ReadLine(), out int exceptionId))
            {
                Console.WriteLine("Invalid exception ID.");
                return;
            }

            await _exceptionService.ResolveExceptionAsync(
                exceptionId, cancellationToken);

            Console.WriteLine("Exception resolved successfully!");
        }

        private static void DisplayExceptions(
            IReadOnlyList<ExceptionCase> exceptions)
        {
            if (exceptions.Count == 0)
            {
                Console.WriteLine("No exception cases found.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("--------------- EXCEPTION CASES ---------------");

            foreach (ExceptionCase exception in exceptions)
            {
                DisplayException(exception);
                Console.WriteLine("-----------------------------------------------");
            }
        }

        private static void DisplayException(ExceptionCase exception)
        {
            Console.WriteLine($"Exception ID : {exception.ExceptionId}");
            Console.WriteLine($"Shipment ID  : {exception.ShipmentId}");
            Console.WriteLine($"Type         : {exception.ExceptionType}");
            Console.WriteLine($"Description  : {exception.Description ?? "N/A"}");
            Console.WriteLine($"Opened At    : {exception.OpenedAt}");
            Console.WriteLine($"Resolved At  : {exception.ResolvedAt?.ToString() ?? "Not resolved"}");
            Console.WriteLine($"Status       : {exception.Status}");
        }
    }
}
