namespace QAPortal_Backend.Shared.DTOs
{
    public class CommentDTO
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public int AnswerId { get; set; }
        public int UserId { get; set; }
        public int? ParentCommentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Username { get; set; }
        public List<CommentDTO> Replies { get; set; } = new List<CommentDTO>();
    }
}