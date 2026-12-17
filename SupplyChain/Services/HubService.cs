
using SupplyChain.Dao;
using SupplyChain.Entity;

namespace SupplyChain.Services
{
    public class HubService
    {
        private readonly IHubDao _hubDao;

        public HubService(IHubDao hubDao)
        {
            _hubDao = hubDao;
        }

        public async Task<int> AddHubAsync(
            Hub hub,
            CancellationToken cancellationToken = default)
        {
            if (hub == null)
                throw new ArgumentNullException(nameof(hub));

            ValidateHub(hub);

            return await _hubDao.AddAsync(
                hub, cancellationToken);
        }

        public async Task<Hub?> GetHubByIdAsync(
            int hubId,
            CancellationToken cancellationToken = default)
        {
            if (hubId <= 0)
                throw new ArgumentException(
                    "Hub ID must be greater than zero.");

            return await _hubDao.GetByIdAsync(
                hubId, cancellationToken);
        }

        public async Task<IReadOnlyList<Hub>> GetAllHubsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _hubDao.GetAllAsync(
                cancellationToken);
        }

        public async Task<bool> UpdateHubAsync(
            Hub hub,
            CancellationToken cancellationToken = default)
        {
            if (hub == null)
                throw new ArgumentNullException(nameof(hub));

            if (hub.HubId <= 0)
                throw new ArgumentException(
                    "Hub ID must be greater than zero.");

            ValidateHub(hub);

            return await _hubDao.UpdateAsync(
                hub, cancellationToken);
        }

        public async Task<bool> DeleteHubAsync(
            int hubId,
            CancellationToken cancellationToken = default)
        {
            if (hubId <= 0)
                throw new ArgumentException(
                    "Hub ID must be greater than zero.");

            return await _hubDao.DeleteAsync(
                hubId, cancellationToken);
        }

        private static void ValidateHub(Hub hub)
        {
            if (string.IsNullOrWhiteSpace(hub.HubName))
                throw new ArgumentException(
                    "Hub name is required.");

            if (string.IsNullOrWhiteSpace(hub.Location))
                throw new ArgumentException(
                    "Hub location is required.");
        }
    }
}
