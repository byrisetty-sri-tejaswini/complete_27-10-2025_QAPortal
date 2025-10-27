// PresentationLayer/Controllers/NotificationController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;
using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly IPushNotificationService _pushNotificationService;
        private readonly IBaseService _baseService;

        public NotificationController(
            IPushNotificationService pushNotificationService,
            IBaseService baseService)
        {
            _pushNotificationService = pushNotificationService;
            _baseService = baseService;
        }

        [HttpGet("vapid-public-key")]
        [AllowAnonymous]
        public IActionResult GetVapidPublicKey()
        {
            var publicKey = _pushNotificationService.GetVapidPublicKey();
            return Ok(new { publicKey });
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] PushSubscriptionDTO subscription)
        {
            var userId = _baseService.GetUserId();
            await _pushNotificationService.SubscribeAsync(userId, subscription);
            await _pushNotificationService.UpdateNotificationPreferenceAsync(userId, true);
            return Ok(new { message = "Subscribed successfully" });
        }

        [HttpPost("unsubscribe")]
        public async Task<IActionResult> Unsubscribe()
        {
            var userId = _baseService.GetUserId();
            await _pushNotificationService.UpdateNotificationPreferenceAsync(userId, false);
            await _pushNotificationService.UnsubscribeAllAsync(userId);
            return Ok(new { message = "Unsubscribed successfully" });
        }

        // Test endpoint
        // [HttpPost("test")]
        // public async Task<IActionResult> SendTestNotification()
        // {
        //     var userId = _baseService.GetUserId();
        //     var payload = new NotificationPayloadDTO
        //     {
        //         Title = "Test Notification",
        //         Body = "This is a test notification from Q&A Portal",
        //         Icon = "/logo.png",
        //         Url = "/questions"
        //     };
        //     await _pushNotificationService.SendNotificationAsync(userId, payload);
        //     return Ok(new { message = "Test notification sent" });
        // }

        // [HttpGet("preference")]
        // public async Task<IActionResult> GetNotificationPreference()
        // {
        //     var userId = _baseService.GetUserId();
        //     var enabled = await _pushNotificationService.GetNotificationPreferenceAsync(userId);
        //     return Ok(new { notificationsEnabled = enabled });
        // }
    }
}