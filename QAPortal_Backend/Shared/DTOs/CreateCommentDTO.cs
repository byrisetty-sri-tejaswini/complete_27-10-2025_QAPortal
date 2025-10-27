namespace QAPortal_Backend.Shared.DTOs {
    public class CreateCommentDTO
    {
        public string Content { get; set; }
        public int AnswerId { get; set; }
        public int? ParentCommentId { get; set; }
    }
}