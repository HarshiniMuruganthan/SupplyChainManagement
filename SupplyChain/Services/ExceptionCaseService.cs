
using SupplyChain.Dao;
using SupplyChain.Entity;
using System.Collections.Generic;

namespace SupplyChain.Services
{
    public class ExceptionCaseService
    {
        private readonly IExceptionCaseDao _exceptionCaseDao;
        private readonly IShipmentDao _shipmentDao;

        public ExceptionCaseService(
            IExceptionCaseDao exceptionCaseDao,
            IShipmentDao shipmentDao)
        {
            _exceptionCaseDao = exceptionCaseDao;
            _shipmentDao = shipmentDao;
        }

        public async Task<int> OpenExceptionAsync(
            int shipmentId,
            string exceptionType,
            string? description,
            CancellationToken cancellationToken = default)
        {
            if (shipmentId <= 0)
                throw new ArgumentException("Invalid shipment ID.");

            if (string.IsNullOrWhiteSpace(exceptionType))
                throw new ArgumentException(
                    "Exception type is required.");

            Shipment? shipment =
                await _shipmentDao.GetByIdAsync(
                    shipmentId, cancellationToken);

            if (shipment == null)
                throw new InvalidOperationException(
                    "Shipment not found.");

            ExceptionCase exceptionCase = new ExceptionCase
            {
                ShipmentId = shipmentId,
                ExceptionType = exceptionType.Trim(),
                Description = string.IsNullOrWhiteSpace(description)
                    ? null
                    : description.Trim(),
                OpenedAt = DateTime.Now,
                ResolvedAt = null,
                Status = "Open"
            };

            return await _exceptionCaseDao.OpenIfNotExistsAsync(
                exceptionCase, cancellationToken);
        }

        public async Task<ExceptionCase?> GetExceptionByIdAsync(
            int exceptionId,
            CancellationToken cancellationToken = default)
        {
            if (exceptionId <= 0)
                throw new ArgumentException("Invalid exception ID.");

            return await _exceptionCaseDao.GetByIdAsync(
                exceptionId, cancellationToken);
        }

        public async Task<IReadOnlyList<ExceptionCase>>
            GetAllExceptionsAsync(
                CancellationToken cancellationToken = default)
        {
            return await _exceptionCaseDao.GetAllAsync(
                cancellationToken);
        }

        public async Task<IReadOnlyList<ExceptionCase>>
            GetExceptionsByShipmentAsync(
                int shipmentId,
                CancellationToken cancellationToken = default)
        {
            if (shipmentId <= 0)
                throw new ArgumentException("Invalid shipment ID.");

            Shipment? shipment =
                await _shipmentDao.GetByIdAsync(
                    shipmentId, cancellationToken);

            if (shipment == null)
                throw new InvalidOperationException(
                    "Shipment not found.");

            return await _exceptionCaseDao.GetByShipmentIdAsync(
                shipmentId, cancellationToken);
        }

        public async Task ResolveExceptionAsync(
            int exceptionId,
            CancellationToken cancellationToken = default)
        {
            if (exceptionId <= 0)
                throw new ArgumentException("Invalid exception ID.");

            ExceptionCase? exceptionCase =
                await _exceptionCaseDao.GetByIdAsync(
                    exceptionId, cancellationToken);

            if (exceptionCase == null)
                throw new InvalidOperationException(
                    "Exception case not found.");

            if (exceptionCase.Status != "Open")
                throw new InvalidOperationException(
                    "This exception is already resolved.");

            bool resolved = await _exceptionCaseDao.ResolveAsync(
                exceptionId,
                DateTime.Now,
                cancellationToken);

            if (!resolved)
                throw new InvalidOperationException(
                    "Unable to resolve the exception.");
        }

        public async Task<int> CheckOverdueShipmentsAsync(
            CancellationToken cancellationToken = default)
        {
            DateTime currentTime = DateTime.Now;

            // Get shipments whose ETA is more than 24 hours overdue.
            IReadOnlyList<Shipment> overdueShipments =
                await _shipmentDao.GetOverdueShipmentsAsync(
                    currentTime, cancellationToken);

            int checkedCount = 0;

            foreach (Shipment shipment in overdueShipments)
            {
                string description =
                    $"Shipment is delayed by more than 24 hours. " +
                    $"Expected delivery time: {shipment.ETA}";

                // OpenIfNotExistsAsync prevents duplicate open delay exceptions.
                await _exceptionCaseDao.OpenIfNotExistsAsync(
                    new ExceptionCase
                    {
                        ShipmentId = shipment.ShipmentId,
                        ExceptionType = "Delay",
                        Description = description,
                        OpenedAt = currentTime,
                        Status = "Open"
                    },
                    cancellationToken);

                checkedCount++;
            }

            return checkedCount;
        }

    }
}
