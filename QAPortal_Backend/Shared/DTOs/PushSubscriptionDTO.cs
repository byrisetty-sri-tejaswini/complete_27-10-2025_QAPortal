namespace QAPortal_Backend.Shared.DTOs
{
    public class PushSubscriptionDTO
    {
        public string Endpoint { get; set; }
        public PushSubscriptionKeysDTO Keys { get; set; }
    }
}