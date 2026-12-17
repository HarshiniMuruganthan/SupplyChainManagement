
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Main
{
    public class CarrierModule
    {
        private readonly CarrierService _carrierService;

        public CarrierModule(CarrierService carrierService)
        {
            _carrierService = carrierService;
        }

        public async Task RunAsync(
            CancellationToken cancellationToken = default)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("          CARRIER MANAGEMENT");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Carrier");
                Console.WriteLine("2. View All Carriers");
                Console.WriteLine("3. Search Carrier");
                Console.WriteLine("4. Update Carrier");
                Console.WriteLine("5. Delete Carrier");
                Console.WriteLine("0. Back");
                Console.WriteLine("========================================");
                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await AddCarrierAsync(cancellationToken);
                            break;

                        case "2":
                            await ViewCarriersAsync(cancellationToken);
                            break;

                        case "3":
                            await SearchCarrierAsync(cancellationToken);
                            break;

                        case "4":
                            await UpdateCarrierAsync(cancellationToken);
                            break;

                        case "5":
                            await DeleteCarrierAsync(cancellationToken);
                            break;

                        case "0":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Invalid menu choice.");
                            break;
                    }
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("Operation cancelled.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Operation failed: {ex.Message}");
                }
            }
        }

        private async Task AddCarrierAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine("\n--- ADD CARRIER ---");

            Carrier carrier = new Carrier();

            Console.Write("Carrier Name: ");
            carrier.CarrierName = Console.ReadLine() ?? "";

            Console.Write("Contact Number: ");
            carrier.ContactNumber = Console.ReadLine() ?? "";

            Console.Write("Fragile Certified? (Y/N): ");
            string? certification = Console.ReadLine();

            carrier.FragileCertified =
                string.Equals(
                    certification,
                    "Y",
                    StringComparison.OrdinalIgnoreCase);

            int carrierId = await _carrierService.AddCarrierAsync(
                carrier, cancellationToken);

            Console.WriteLine(
                $"Carrier added successfully! Carrier ID: {carrierId}");
        }

        private async Task ViewCarriersAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine("\n--- CARRIER LIST ---");

            IReadOnlyList<Carrier> carriers =
                await _carrierService.GetAllCarriersAsync(
                    cancellationToken);

            if (carriers.Count == 0)
            {
                Console.WriteLine("No carriers found.");
                return;
            }

            Console.WriteLine(
                "----------------------------------------------------------------");

            Console.WriteLine(
                $"{"ID",-6} {"CARRIER NAME",-25} {"CONTACT",-18} {"FRAGILE CERTIFIED"}");

            Console.WriteLine(
                "----------------------------------------------------------------");

            foreach (Carrier carrier in carriers)
            {
                Console.WriteLine(
                    $"{carrier.CarrierId,-6} " +
                    $"{carrier.CarrierName,-25} " +
                    $"{carrier.ContactNumber,-18} " +
                    $"{(carrier.FragileCertified ? "Yes" : "No")}");
            }

            Console.WriteLine(
                "----------------------------------------------------------------");
        }

        private async Task SearchCarrierAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("\nEnter Carrier ID: ");

            if (!int.TryParse(Console.ReadLine(), out int carrierId))
            {
                Console.WriteLine("Please enter a valid numeric ID.");
                return;
            }

            Carrier? carrier =
                await _carrierService.GetCarrierByIdAsync(
                    carrierId, cancellationToken);

            if (carrier == null)
            {
                Console.WriteLine("Carrier not found.");
                return;
            }

            Console.WriteLine("\nCarrier Details");
            Console.WriteLine($"ID                : {carrier.CarrierId}");
            Console.WriteLine($"Name              : {carrier.CarrierName}");
            Console.WriteLine($"Contact           : {carrier.ContactNumber}");
            Console.WriteLine(
                $"Fragile Certified : {(carrier.FragileCertified ? "Yes" : "No")}");
        }

        private async Task UpdateCarrierAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("\nEnter Carrier ID to update: ");

            if (!int.TryParse(Console.ReadLine(), out int carrierId))
            {
                Console.WriteLine("Please enter a valid numeric ID.");
                return;
            }

            Carrier? carrier =
                await _carrierService.GetCarrierByIdAsync(
                    carrierId, cancellationToken);

            if (carrier == null)
            {
                Console.WriteLine("Carrier not found.");
                return;
            }

            Console.WriteLine("Enter updated carrier details.");

            Console.Write("Carrier Name: ");
            carrier.CarrierName = Console.ReadLine() ?? "";

            Console.Write("Contact Number: ");
            carrier.ContactNumber = Console.ReadLine() ?? "";

            Console.Write("Fragile Certified? (Y/N): ");
            string? certification = Console.ReadLine();

            carrier.FragileCertified =
                string.Equals(
                    certification,
                    "Y",
                    StringComparison.OrdinalIgnoreCase);

            bool updated =
                await _carrierService.UpdateCarrierAsync(
                    carrier, cancellationToken);

            Console.WriteLine(
                updated ? "Carrier updated successfully."
                        : "Carrier update failed.");
        }

        private async Task DeleteCarrierAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("\nEnter Carrier ID to delete: ");

            if (!int.TryParse(Console.ReadLine(), out int carrierId))
            {
                Console.WriteLine("Please enter a valid numeric ID.");
                return;
            }

            bool deleted =
                await _carrierService.DeleteCarrierAsync(
                    carrierId, cancellationToken);

            Console.WriteLine(
                deleted ? "Carrier deleted successfully."
                        : "Carrier not found.");
        }
    }
}
