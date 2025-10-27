namespace QAPortal_Backend.Shared.DTOs
{
    public class QuestionStatusUpdateDTO
    {
        public int QuestionId { get; set; }
        public string Status { get; set; }
        public string? RejectionComment{ get; set; }
    }
}