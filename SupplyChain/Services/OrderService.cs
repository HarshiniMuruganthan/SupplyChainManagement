
using SupplyChain.Dao;
using SupplyChain.Entity;

namespace SupplyChain.Services
{
    public class OrderService
    {
        private readonly IOrderDao _orderDao;
        private readonly ICustomerDao _customerDao;

        public OrderService(
            IOrderDao orderDao,
            ICustomerDao customerDao)
        {
            _orderDao = orderDao;
            _customerDao = customerDao;
        }

        // Calculate freight based on weight
        public decimal CalculateFreight(decimal weight)
        {
            if (weight <= 0)
            {
                throw new ArgumentException(
                    "Weight must be greater than zero.");
            }

            if (weight <= 1)
                return 50m;

            if (weight <= 5)
                return 100m;

            if (weight <= 10)
                return 200m;

            return 300m;
        }

        // Add a new order
        public async Task<int> AddOrderAsync(
            Order order,
            CancellationToken cancellationToken = default)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            if (order.CustomerId <= 0)
            {
                throw new ArgumentException(
                    "Invalid customer ID.");
            }

            if (order.Weight <= 0)
            {
                throw new ArgumentException(
                    "Order weight must be greater than zero.");
            }

            // Check whether customer exists
            var customer = await _customerDao.GetByIdAsync(
                order.CustomerId, cancellationToken);

            if (customer == null)
            {
                throw new InvalidOperationException(
                    "Customer does not exist.");
            }

            // Set order date automatically
            order.OrderDate = DateTime.Now;

            // Calculate freight charge
            order.FreightCharge = CalculateFreight(order.Weight);

            return await _orderDao.AddAsync(
                order, cancellationToken);
        }

        // Get order by ID
        public async Task<Order?> GetOrderByIdAsync(
            int orderId,
            CancellationToken cancellationToken = default)
        {
            if (orderId <= 0)
            {
                throw new ArgumentException(
                    "Order ID must be greater than zero.");
            }

            return await _orderDao.GetByIdAsync(
                orderId, cancellationToken);
        }

        // Get all orders
        public async Task<IReadOnlyList<Order>> GetAllOrdersAsync(
            CancellationToken cancellationToken = default)
        {
            return await _orderDao.GetAllAsync(cancellationToken);
        }

        // Update an order
        public async Task<bool> UpdateOrderAsync(
            Order order,
            CancellationToken cancellationToken = default)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            if (order.OrderId <= 0)
            {
                throw new ArgumentException(
                    "Invalid order ID.");
            }

            if (order.CustomerId <= 0 || order.Weight <= 0)
            {
                throw new ArgumentException(
                    "Customer ID and weight must be valid.");
            }

            var customer = await _customerDao.GetByIdAsync(
                order.CustomerId, cancellationToken);

            if (customer == null)
            {
                throw new InvalidOperationException(
                    "Customer does not exist.");
            }

            // Recalculate freight charge
            order.FreightCharge = CalculateFreight(order.Weight);

            return await _orderDao.UpdateAsync(
                order, cancellationToken);
        }

        // Delete an order
        public async Task<bool> DeleteOrderAsync(
            int orderId,
            CancellationToken cancellationToken = default)
        {
            if (orderId <= 0)
            {
                throw new ArgumentException(
                    "Order ID must be greater than zero.");
            }

            return await _orderDao.DeleteAsync(
                orderId, cancellationToken);
        }
    }
}
