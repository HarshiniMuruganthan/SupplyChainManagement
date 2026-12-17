
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Main
{
    public class HubModule
    {
        private readonly HubService _hubService;

        public HubModule(HubService hubService)
        {
            _hubService = hubService;
        }

        public async Task RunAsync(
            CancellationToken cancellationToken = default)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("            HUB MANAGEMENT");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Hub");
                Console.WriteLine("2. View All Hubs");
                Console.WriteLine("3. Search Hub");
                Console.WriteLine("4. Update Hub");
                Console.WriteLine("5. Delete Hub");
                Console.WriteLine("0. Back");
                Console.WriteLine("========================================");
                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await AddHubAsync(cancellationToken);
                            break;

                        case "2":
                            await ViewHubsAsync(cancellationToken);
                            break;

                        case "3":
                            await SearchHubAsync(cancellationToken);
                            break;

                        case "4":
                            await UpdateHubAsync(cancellationToken);
                            break;

                        case "5":
                            await DeleteHubAsync(cancellationToken);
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

        private async Task AddHubAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine("\n--- ADD HUB ---");

            Hub hub = new Hub();

            Console.Write("Hub Name: ");
            hub.HubName = Console.ReadLine() ?? "";

            Console.Write("Location: ");
            hub.Location = Console.ReadLine() ?? "";

            int hubId = await _hubService.AddHubAsync(
                hub, cancellationToken);

            Console.WriteLine(
                $"Hub added successfully! Hub ID: {hubId}");
        }

        private async Task ViewHubsAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine("\n--- HUB LIST ---");

            IReadOnlyList<Hub> hubs =
                await _hubService.GetAllHubsAsync(
                    cancellationToken);

            if (hubs.Count == 0)
            {
                Console.WriteLine("No hubs found.");
                return;
            }

            Console.WriteLine(
                "---------------------------------------------------------");

            Console.WriteLine(
                $"{"ID",-8} {"HUB NAME",-25} {"LOCATION"}");

            Console.WriteLine(
                "---------------------------------------------------------");

            foreach (Hub hub in hubs)
            {
                Console.WriteLine(
                    $"{hub.HubId,-8} " +
                    $"{hub.HubName,-25} " +
                    $"{hub.Location}");
            }

            Console.WriteLine(
                "---------------------------------------------------------");
        }

        private async Task SearchHubAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("\nEnter Hub ID: ");

            if (!int.TryParse(Console.ReadLine(), out int hubId))
            {
                Console.WriteLine("Please enter a valid numeric ID.");
                return;
            }

            Hub? hub =
                await _hubService.GetHubByIdAsync(
                    hubId, cancellationToken);

            if (hub == null)
            {
                Console.WriteLine("Hub not found.");
                return;
            }

            Console.WriteLine("\nHub Details");
            Console.WriteLine($"ID       : {hub.HubId}");
            Console.WriteLine($"Name     : {hub.HubName}");
            Console.WriteLine($"Location : {hub.Location}");
        }

        private async Task UpdateHubAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("\nEnter Hub ID to update: ");

            if (!int.TryParse(Console.ReadLine(), out int hubId))
            {
                Console.WriteLine("Please enter a valid numeric ID.");
                return;
            }

            Hub? hub =
                await _hubService.GetHubByIdAsync(
                    hubId, cancellationToken);

            if (hub == null)
            {
                Console.WriteLine("Hub not found.");
                return;
            }

            Console.WriteLine("Enter updated hub details.");

            Console.Write("Hub Name: ");
            hub.HubName = Console.ReadLine() ?? "";

            Console.Write("Location: ");
            hub.Location = Console.ReadLine() ?? "";

            bool updated =
                await _hubService.UpdateHubAsync(
                    hub, cancellationToken);

            Console.WriteLine(
                updated ? "Hub updated successfully."
                        : "Hub update failed.");
        }

        private async Task DeleteHubAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("\nEnter Hub ID to delete: ");

            if (!int.TryParse(Console.ReadLine(), out int hubId))
            {
                Console.WriteLine("Please enter a valid numeric ID.");
                return;
            }

            bool deleted =
                await _hubService.DeleteHubAsync(
                    hubId, cancellationToken);

            Console.WriteLine(
                deleted ? "Hub deleted successfully."
                        : "Hub not found.");
        }
    }
}
