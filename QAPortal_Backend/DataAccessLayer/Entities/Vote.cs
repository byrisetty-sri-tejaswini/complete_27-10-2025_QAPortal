namespace QAPortal_Backend.DataAccessLayer.Entities
{
    public class Vote
    {
        public int Id { get; set; }
        public int AnswerId { get; set; }
        public Answer Answer { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string VoteType { get; set; } // "up" or "down"
        public DateTime CreatedAt { get; set; }
    }
}