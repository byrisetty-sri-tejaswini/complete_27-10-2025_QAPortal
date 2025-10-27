// DataAccessLayer/Interfaces/IPushSubscriptionRepository.cs
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.DataAccessLayer.Interfaces
{
    public interface IPushSubscriptionRepository : IGenericRepository<PushSubscription>
    {
        Task<PushSubscription?> GetByUserAndEndpointAsync(int userId, string endpoint);
        Task<List<PushSubscription>> GetByUserIdAsync(int userId);
        IQueryable<PushSubscription> GetQueryableByUserId(int userId);
    }
}