// DataAccessLayer/Entities/PushSubscription.cs
namespace QAPortal_Backend.DataAccessLayer.Entities
{
    public class PushSubscription
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Endpoint { get; set; }
        public string P256dh { get; set; }
        public string Auth { get; set; }
        public bool IsEnabled { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public User User { get; set; }
    }
}