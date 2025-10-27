// DataAccessLayer/Repositories/PushSubscriptionRepository.cs
using Microsoft.EntityFrameworkCore;
using QAPortal_Backend.DataAccessLayer.Data;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.DataAccessLayer.Interfaces;

namespace QAPortal_Backend.DataAccessLayer.Repositories
{
    public class PushSubscriptionRepository : GenericRepository<PushSubscription>, IPushSubscriptionRepository
    {
        public PushSubscriptionRepository(QAPortalDbContext context) : base(context)
        {
        }

        public async Task<PushSubscription?> GetByUserAndEndpointAsync(int userId, string endpoint)
        {
            return await GetAll()
                .FirstOrDefaultAsync(ps => ps.UserId == userId && ps.Endpoint == endpoint);
        }

        public async Task<List<PushSubscription>> GetByUserIdAsync(int userId)
        {
            return await GetAll()
                .Where(ps => ps.UserId == userId)
                .ToListAsync();
        }

        public IQueryable<PushSubscription> GetQueryableByUserId(int userId)
        {
            return GetAll().Where(ps => ps.UserId == userId);
        }
    }
}