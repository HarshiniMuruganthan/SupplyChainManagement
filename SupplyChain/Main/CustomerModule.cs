
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Main
{
    public class CustomerModule
    {
        private readonly CustomerService _customerService;

        public CustomerModule(CustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task RunAsync(
            CancellationToken cancellationToken = default)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("         CUSTOMER MANAGEMENT");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. View All Customers");
                Console.WriteLine("3. Search Customer");
                Console.WriteLine("4. Update Customer");
                Console.WriteLine("5. Delete Customer");
                Console.WriteLine("0. Back");
                Console.WriteLine("========================================");
                Console.Write("Enter your choice: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await AddCustomerAsync(cancellationToken);
                            break;

                        case "2":
                            await ViewCustomersAsync(cancellationToken);
                            break;

                        case "3":
                            await SearchCustomerAsync(cancellationToken);
                            break;

                        case "4":
                            await UpdateCustomerAsync(cancellationToken);
                            break;

                        case "5":
                            await DeleteCustomerAsync(cancellationToken);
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

        private async Task AddCustomerAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine("\n--- ADD CUSTOMER ---");

            Customer customer = new Customer();

            Console.Write("Customer Name: ");
            customer.CustomerName = Console.ReadLine() ?? "";

            Console.Write("Phone: ");
            customer.Phone = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            customer.Email = Console.ReadLine() ?? "";

            Console.Write("Address: ");
            customer.Address = Console.ReadLine() ?? "";

            int customerId = await _customerService.AddCustomerAsync(
                customer, cancellationToken);

            Console.WriteLine(
                $"Customer added successfully! Customer ID: {customerId}");
        }

        private async Task ViewCustomersAsync(
            CancellationToken cancellationToken)
        {
            Console.WriteLine("\n--- CUSTOMER LIST ---");

            IReadOnlyList<Customer> customers =
                await _customerService.GetAllCustomersAsync(
                    cancellationToken);

            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.");
                return;
            }

            Console.WriteLine(
                "--------------------------------------------------------------------------");

            Console.WriteLine(
                $"{"ID",-6} {"NAME",-20} {"PHONE",-15} {"EMAIL",-25} {"ADDRESS"}");

            Console.WriteLine(
                "--------------------------------------------------------------------------");

            foreach (Customer customer in customers)
            {
                Console.WriteLine(
                    $"{customer.CustomerId,-6} " +
                    $"{customer.CustomerName,-20} " +
                    $"{customer.Phone,-15} " +
                    $"{customer.Email,-25} " +
                    $"{customer.Address}");
            }

            Console.WriteLine(
                "--------------------------------------------------------------------------");
        }

        private async Task SearchCustomerAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("\nEnter Customer ID: ");

            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Please enter a valid numeric ID.");
                return;
            }

            Customer? customer =
                await _customerService.GetCustomerByIdAsync(
                    customerId, cancellationToken);

            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            Console.WriteLine("\nCustomer Details");
            Console.WriteLine($"ID      : {customer.CustomerId}");
            Console.WriteLine($"Name    : {customer.CustomerName}");
            Console.WriteLine($"Phone   : {customer.Phone}");
            Console.WriteLine($"Email   : {customer.Email}");
            Console.WriteLine($"Address : {customer.Address}");
        }

        private async Task UpdateCustomerAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("\nEnter Customer ID to update: ");

            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Please enter a valid numeric ID.");
                return;
            }

            Customer? customer =
                await _customerService.GetCustomerByIdAsync(
                    customerId, cancellationToken);

            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            Console.WriteLine("Enter the new customer details.");

            Console.Write("Customer Name: ");
            customer.CustomerName = Console.ReadLine() ?? "";

            Console.Write("Phone: ");
            customer.Phone = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            customer.Email = Console.ReadLine() ?? "";

            Console.Write("Address: ");
            customer.Address = Console.ReadLine() ?? "";

            bool updated =
                await _customerService.UpdateCustomerAsync(
                    customer, cancellationToken);

            Console.WriteLine(
                updated ? "Customer updated successfully."
                        : "Customer update failed.");
        }

        private async Task DeleteCustomerAsync(
            CancellationToken cancellationToken)
        {
            Console.Write("\nEnter Customer ID to delete: ");

            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Please enter a valid numeric ID.");
                return;
            }

            bool deleted =
                await _customerService.DeleteCustomerAsync(
                    customerId, cancellationToken);

            Console.WriteLine(
                deleted ? "Customer deleted successfully."
                        : "Customer not found.");
        }
    }
}
