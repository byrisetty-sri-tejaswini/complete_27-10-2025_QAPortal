// BusinessLogicLayer/Services/PushNotificationService.cs
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WebPush;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.BusinessLogicLayer.Services
{
    public class PushNotificationService : IPushNotificationService
    {
        private readonly IPushSubscriptionRepository _subscriptionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PushNotificationService> _logger;
        private readonly string _vapidPublicKey;
        private readonly string _vapidPrivateKey;
        private readonly string _vapidSubject;

        public PushNotificationService(
            IPushSubscriptionRepository subscriptionRepository,
            IUserRepository userRepository,
            IConfiguration configuration,
            ILogger<PushNotificationService> logger)
        {
            _subscriptionRepository = subscriptionRepository;
            _userRepository = userRepository;
            _configuration = configuration;
            _logger = logger;

            _vapidPublicKey = _configuration["VapidKeys:PublicKey"]
                ?? throw new InvalidOperationException("VAPID public key not configured");
            _vapidPrivateKey = _configuration["VapidKeys:PrivateKey"]
                ?? throw new InvalidOperationException("VAPID private key not configured");
            _vapidSubject = _configuration["VapidKeys:Subject"]
                ?? "mailto:admin@qaportal.com";
        }

        public string GetVapidPublicKey()
        {
            return _vapidPublicKey;
        }

        public async Task SubscribeAsync(int userId, PushSubscriptionDTO subscription)
        {
            var existing = await _subscriptionRepository
                .GetByUserAndEndpointAsync(userId, subscription.Endpoint);

            if (existing != null)
            {
                existing.P256dh = subscription.Keys.P256dh;
                existing.Auth = subscription.Keys.Auth;
                existing.IsEnabled = true;
                await _subscriptionRepository.UpdateAsync(existing);
            }
            else
            {
                var newSubscription = new QAPortal_Backend.DataAccessLayer.Entities.PushSubscription
                {
                    UserId = userId,
                    Endpoint = subscription.Endpoint,
                    P256dh = subscription.Keys.P256dh,
                    Auth = subscription.Keys.Auth,
                    IsEnabled = true,
                    CreatedAt = DateTime.UtcNow
                };
                await _subscriptionRepository.AddAsync(newSubscription);
            }
        }

        public async Task UnsubscribeAllAsync(int userId)
        {
            var subscriptions = await _subscriptionRepository.GetByUserIdAsync(userId);
            foreach (var subscription in subscriptions)
            {
                await _subscriptionRepository.DeleteAsync(subscription);
            }
        }

        public async Task UpdateNotificationPreferenceAsync(int userId, bool enabled)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user != null)
            {
                user.NotificationsEnabled = enabled;
                await _userRepository.UpdateAsync(user);
            }
        }

        public async Task<bool> GetNotificationPreferenceAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            return user?.NotificationsEnabled ?? false;
        }

        public async Task SendNotificationAsync(int userId, NotificationPayloadDTO payload)
        {
            // Check if user has notifications enabled
            var notificationsEnabled = await GetNotificationPreferenceAsync(userId);
            if (!notificationsEnabled)
            {
                _logger.LogInformation("Notifications disabled for user {UserId}", userId);
                return;
            }

            var subscriptions = await _subscriptionRepository.GetByUserIdAsync(userId);
            var activeSubscriptions = subscriptions.Where(s => s.IsEnabled).ToList();

            foreach (var subscription in activeSubscriptions)
            {
                try
                {
                    await SendPushNotification(subscription, payload);
                    _logger.LogInformation("Notification sent to user {UserId}", userId);
                }
                catch (WebPushException ex)
                {
                    _logger.LogError(ex, "Failed to send notification to user {UserId}", userId);
                    if (ex.StatusCode == System.Net.HttpStatusCode.Gone ||
                        ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        await _subscriptionRepository.DeleteAsync(subscription);
                    }
                }
            }
        }

        private async Task SendPushNotification(QAPortal_Backend.DataAccessLayer.Entities.PushSubscription subscription, NotificationPayloadDTO payload)
        {
            var pushSubscription = new WebPush.PushSubscription(
                subscription.Endpoint,
                subscription.P256dh,
                subscription.Auth
            );

            var vapidDetails = new VapidDetails(
                _vapidSubject,
                _vapidPublicKey,
                _vapidPrivateKey
            );

            var webPushClient = new WebPushClient();
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            var payloadJson = JsonSerializer.Serialize(payload,options);


            await webPushClient.SendNotificationAsync(
                pushSubscription,
                payloadJson,
                vapidDetails
            );
        }
    }
}