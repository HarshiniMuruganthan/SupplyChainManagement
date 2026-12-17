
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using SupplyChain.Dao;
using SupplyChain.Database;
using SupplyChain.Main;
using SupplyChain.Services;
using SupplyChain.Util;

namespace SupplyChain
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            ServiceCollection services = new ServiceCollection();

            // Register application configuration
            services.AddSingleton<IConfiguration>(configuration);

            // Database connection factory
            services.AddSingleton<DbConnectionFactory>();

            // Customer
            services.AddScoped<ICustomerDao, CustomerDatabaseService>();
            services.AddScoped<CustomerService>();
            services.AddScoped<CustomerModule>();

            // Carrier
            services.AddScoped<ICarrierDao, CarrierDatabaseService>();
            services.AddScoped<CarrierService>();
            services.AddScoped<CarrierModule>();

            // Hub
            services.AddScoped<IHubDao, HubDatabaseService>();
            services.AddScoped<HubService>();
            services.AddScoped<HubModule>();

            // Order
            services.AddScoped<IOrderDao, OrderDatabaseService>();
            services.AddScoped<OrderService>();
            services.AddScoped<OrderModule>();

            // Shipment
            services.AddScoped<IShipmentDao, ShipmentDatabaseService>();
            services.AddScoped<ShipmentService>();
            services.AddScoped<ShipmentModule>();

            // Scan Event
            services.AddScoped<IScanEventDao, ScanEventDatabaseService>();
            services.AddScoped<ScanEventService>();
            services.AddScoped<ScanEventModule>();

            // Exception Management
            services.AddScoped<IExceptionCaseDao, ExceptionCaseDatabaseService>();
            services.AddScoped<ExceptionCaseService>();
            services.AddScoped<ExceptionCaseModule>();

            // Reports
            services.AddScoped<IReportDao, ReportDatabaseService>();
            services.AddScoped<ReportService>();
            services.AddScoped<ReportModule>();

            using ServiceProvider serviceProvider =
                services.BuildServiceProvider();

            using IServiceScope scope =
                serviceProvider.CreateScope();

            IServiceProvider provider = scope.ServiceProvider;

            // Background delay monitor
            using CancellationTokenSource monitorCts =
                new CancellationTokenSource();

            ExceptionCaseService exceptionService =
                provider.GetRequiredService<ExceptionCaseService>();

            Task monitorTask = RunDelayMonitorAsync(
                exceptionService,
                monitorCts.Token);

            bool running = true;

            try
            {
                while (running)
                {
                    Console.WriteLine();
                    Console.WriteLine("========================================");
                    Console.WriteLine("   SUPPLY CHAIN MANAGEMENT SYSTEM");
                    Console.WriteLine("========================================");
                    Console.WriteLine("1. Customer Management");
                    Console.WriteLine("2. Carrier Management");
                    Console.WriteLine("3. Hub Management");
                    Console.WriteLine("4. Order Management");
                    Console.WriteLine("5. Shipment Management");
                    Console.WriteLine("6. Scan Event Management");
                    Console.WriteLine("7. Exception Management");
                    Console.WriteLine("8. Reports");
                    Console.WriteLine("0. Exit");
                    Console.Write("Enter your choice: ");

                    string? choice = Console.ReadLine();

                    try
                    {
                        switch (choice)
                        {
                            case "1":
                                await provider
                                    .GetRequiredService<CustomerModule>()
                                    .RunAsync();
                                break;

                            case "2":
                                await provider
                                    .GetRequiredService<CarrierModule>()
                                    .RunAsync();
                                break;

                            case "3":
                                await provider
                                    .GetRequiredService<HubModule>()
                                    .RunAsync();
                                break;

                            case "4":
                                await provider
                                    .GetRequiredService<OrderModule>()
                                    .RunAsync();
                                break;

                            case "5":
                                await provider
                                    .GetRequiredService<ShipmentModule>()
                                    .RunAsync();
                                break;

                            case "6":
                                await provider
                                    .GetRequiredService<ScanEventModule>()
                                    .RunAsync();
                                break;

                            case "7":
                                await provider
                                    .GetRequiredService<ExceptionCaseModule>()
                                    .RunAsync();
                                break;
                            case "8":
                                await provider
                                    .GetRequiredService<ReportModule>()
                                    .RunAsync();
                                break;


                            case "0":
                                running = false;
                                Console.WriteLine("Exiting application...");
                                break;

                            default:
                                Console.WriteLine("Invalid choice. Try again.");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(
                            $"Application Error: {ex.Message}");
                    }
                }
            }
            finally
            {
                // Stop the background monitor safely
                monitorCts.Cancel();

                try
                {
                    await monitorTask;
                }
                catch (OperationCanceledException)
                {
                    // Expected during application shutdown
                }

                Console.WriteLine("Delay monitor stopped.");
            }
        }

        // Automatically checks overdue shipments
        private static async Task RunDelayMonitorAsync(
            ExceptionCaseService exceptionService,
            CancellationToken cancellationToken)
        {
            using PeriodicTimer timer =
                new PeriodicTimer(TimeSpan.FromMinutes(5));

            try
            {
                while (true)
                {
                    try
                    {
                        int checkedCount =
                            await exceptionService.CheckOverdueShipmentsAsync(
                                cancellationToken);

                        if (checkedCount > 0)
                        {
                            Console.WriteLine(
                                $"\n[DELAY MONITOR] Checked {checkedCount} overdue shipment(s).");
                        }
                    }
                    catch (OperationCanceledException)
                        when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(
                            $"\n[DELAY MONITOR ERROR] {ex.Message}");
                    }

                    await timer.WaitForNextTickAsync(cancellationToken);
                }
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Normal shutdown
            }
        }
    }
}
