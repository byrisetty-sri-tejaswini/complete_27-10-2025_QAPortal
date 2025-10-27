namespace QAPortal_Backend.Shared.DTOs
{
    public class QuestionDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsEnded { get; set; }
        
        public int? UserId { get; set; }
        public string? Username { get; set; } 
        public string Status { get; set; }
        public string? RejectionComment{ get; set; }
        public List<AnswerDTO> Answers { get; set; } = new List<AnswerDTO>();
    }
}