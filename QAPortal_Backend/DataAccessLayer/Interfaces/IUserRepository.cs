using Microsoft.Identity.Client;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.Shared.Enums;

namespace QAPortal_Backend.DataAccessLayer.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        IQueryable<User> GetQueryableByUsername(string username);
        IQueryable<User> GetQueryableByEmail(string email);
        Task<List<User>> GetAdminAsync();
        IQueryable<User> GetQueryableByRole(UserRole userRole);
    }
}