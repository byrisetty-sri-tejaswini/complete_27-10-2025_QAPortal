// BusinessLogicLayer/Interfaces/IPushNotificationService.cs
using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.BusinessLogicLayer.Interfaces
{
    public interface IPushNotificationService
    {
        Task SubscribeAsync(int userId, PushSubscriptionDTO subscription);
        Task UnsubscribeAllAsync(int userId);
        Task UpdateNotificationPreferenceAsync(int userId, bool enabled);
        Task<bool> GetNotificationPreferenceAsync(int userId);
        Task SendNotificationAsync(int userId, NotificationPayloadDTO payload);
        string GetVapidPublicKey();
    }
}