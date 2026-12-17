
using SupplyChain.Dao;
using SupplyChain.Entity;

namespace SupplyChain.Services
{
    public class CarrierService
    {
        private readonly ICarrierDao _carrierDao;

        public CarrierService(ICarrierDao carrierDao)
        {
            _carrierDao = carrierDao;
        }

        public async Task<int> AddCarrierAsync(
            Carrier carrier,
            CancellationToken cancellationToken = default)
        {
            if (carrier == null)
                throw new ArgumentNullException(nameof(carrier));

            ValidateCarrier(carrier);

            return await _carrierDao.AddAsync(
                carrier, cancellationToken);
        }

        public async Task<Carrier?> GetCarrierByIdAsync(
            int carrierId,
            CancellationToken cancellationToken = default)
        {
            if (carrierId <= 0)
                throw new ArgumentException(
                    "Carrier ID must be greater than zero.");

            return await _carrierDao.GetByIdAsync(
                carrierId, cancellationToken);
        }

        public async Task<IReadOnlyList<Carrier>> GetAllCarriersAsync(
            CancellationToken cancellationToken = default)
        {
            return await _carrierDao.GetAllAsync(
                cancellationToken);
        }

        public async Task<bool> UpdateCarrierAsync(
            Carrier carrier,
            CancellationToken cancellationToken = default)
        {
            if (carrier == null)
                throw new ArgumentNullException(nameof(carrier));

            if (carrier.CarrierId <= 0)
                throw new ArgumentException(
                    "Carrier ID must be greater than zero.");

            ValidateCarrier(carrier);

            return await _carrierDao.UpdateAsync(
                carrier, cancellationToken);
        }

        public async Task<bool> DeleteCarrierAsync(
            int carrierId,
            CancellationToken cancellationToken = default)
        {
            if (carrierId <= 0)
                throw new ArgumentException(
                    "Carrier ID must be greater than zero.");

            return await _carrierDao.DeleteAsync(
                carrierId, cancellationToken);
        }

        private static void ValidateCarrier(Carrier carrier)
        {
            if (string.IsNullOrWhiteSpace(carrier.CarrierName))
                throw new ArgumentException(
                    "Carrier name is required.");

            if (string.IsNullOrWhiteSpace(carrier.ContactNumber))
                throw new ArgumentException(
                    "Carrier contact number is required.");

            if (carrier.ContactNumber.Length > 15)
                throw new ArgumentException(
                    "Contact number cannot exceed 15 characters.");
        }
    }
}
